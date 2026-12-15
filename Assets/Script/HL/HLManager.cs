
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HLManager : MonoBehaviour
{
    [Header("デッキ")]
    [SerializeField] private HighLowDeck deck;

    [Header("カード表示")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform cardArea;
    [SerializeField] private Sprite backImage;

    [Header("HIGH・LOWボタン")]
    [SerializeField] private Button highButton;
    [SerializeField] private Button lowButton;

    [Header("ボタン押下演出")]
    [SerializeField] private float buttonFlashDuration = 0.5f;
    [SerializeField, Range(0f, 1f)]
    private float buttonFlashAlpha = 0.3f;

    private CanvasGroup highButtonCanvasGroup;
    private CanvasGroup lowButtonCanvasGroup;

    private Coroutine highFlashCoroutine;
    private Coroutine lowFlashCoroutine;

    [Header("ターン管理")]
    [SerializeField] private HighLowTurnManager turnManager;

    [Header("スコア管理")]
    [SerializeField] private HighLowScoreManager scoreManager;

    [Header("能力管理")]
    [SerializeField] private HighLowAbilityManager abilityManager;

    [Header("タイマー管理")]
    [SerializeField] private HighLowTimerManager timerManager;

    [Header("カウントダウン管理")]
    [SerializeField] private CountdownManager countdownManager;

    [Header("残り枚数表示")]
    [SerializeField] private TextMeshProUGUI remainingCardsText;

    [Header("UI管理")]
    [SerializeField] private HLUIManager uiManager;

    [Header("リザルト")]
    [SerializeField] private string resultSceneName = "HLResult";

    public enum Prediction
    {
        None,
        High,
        Low
    }

    private Prediction currentPrediction = Prediction.None;

    private GameObject currentCardObject;

    private HighLowDeck.CardData currentCard;
    private HighLowDeck.CardData previousCard;

    public Prediction CurrentPrediction => currentPrediction;

    private bool lastRevolutionState;
    private bool revolutionStateInitialized = false;

    // ゲーム終了管理
    private bool gameEnded = false;

    // カウントダウン中かどうか
    private bool isWaitingForCountdown = false;

    private void Start()
    {
        if (highButton != null)
        {
            highButton.onClick.AddListener(OnHighButtonClicked);

            highButtonCanvasGroup =
                highButton.GetComponent<CanvasGroup>();

            if (highButtonCanvasGroup == null)
            {
                highButtonCanvasGroup =
                    highButton.gameObject.AddComponent<CanvasGroup>();
            }
        }

        if (lowButton != null)
        {
            lowButton.onClick.AddListener(OnLowButtonClicked);

            lowButtonCanvasGroup =
                lowButton.GetComponent<CanvasGroup>();

            if (lowButtonCanvasGroup == null)
            {
                lowButtonCanvasGroup =
                    lowButton.gameObject.AddComponent<CanvasGroup>();
            }
        }

        // タイマー終了イベント登録
        if (timerManager != null)
            timerManager.OnTimeUp += FinishGame;

        if (turnManager != null)
            turnManager.OnBothPlayersFinished += HandleBothPlayersFinished;

        StartGame();
    }

    private void Update()
    {
        CheckRevolutionState();
    }

    private void OnDestroy()
    {
        if (highButton != null)
            highButton.onClick.RemoveListener(OnHighButtonClicked);

        if (lowButton != null)
            lowButton.onClick.RemoveListener(OnLowButtonClicked);

        if (timerManager != null)
            timerManager.OnTimeUp -= FinishGame;

        if (turnManager != null)
            turnManager.OnBothPlayersFinished -= HandleBothPlayersFinished;
    }

    // =========================
    // ボタン押下演出
    // =========================

    private void PlayButtonFlash(Prediction prediction)
    {
        if (prediction == Prediction.High)
        {
            if (highButtonCanvasGroup == null)
                return;

            if (highFlashCoroutine != null)
                StopCoroutine(highFlashCoroutine);

            highFlashCoroutine =
                StartCoroutine(FlashPredictionButton(highButtonCanvasGroup, true));
        }
        else if (prediction == Prediction.Low)
        {
            if (lowButtonCanvasGroup == null)
                return;

            if (lowFlashCoroutine != null)
                StopCoroutine(lowFlashCoroutine);

            lowFlashCoroutine =
                StartCoroutine(FlashPredictionButton(lowButtonCanvasGroup, false));
        }
    }

    private IEnumerator FlashPredictionButton(
        CanvasGroup targetGroup,
        bool isHigh)
    {
        if (targetGroup == null)
            yield break;

        targetGroup.alpha = buttonFlashAlpha;

        yield return new WaitForSeconds(buttonFlashDuration);

        if (targetGroup != null)
            targetGroup.alpha = 1f;

        if (isHigh)
            highFlashCoroutine = null;
        else
            lowFlashCoroutine = null;
    }

    // =========================
    // ゲーム開始準備
    // =========================

    public void StartGame()
    {
        gameEnded = false;
        isWaitingForCountdown = true;

        if (deck == null ||
            turnManager == null ||
            scoreManager == null ||
            timerManager == null ||
            countdownManager == null)
        {
            Debug.LogError("HLManagerの参照が不足しています！");
            return;
        }

        // 既存のカードを削除
        if (currentCardObject != null)
        {
            Destroy(currentCardObject);
            currentCardObject = null;
        }

        // カード情報をリセット
        currentCard = null;
        previousCard = null;

        // HIGH・LOWボタンを無効化
        SetButtonsInteractable(false);

        // デッキ初期化
        deck.CreateDeck();

        // ターン管理初期化
        turnManager.Initialize();

        // 能力管理初期化
        if (abilityManager != null)
            abilityManager.Initialize();

        // スコア初期化
        scoreManager.Initialize();

        // タイマー初期化
        timerManager.Initialize();
        timerManager.StopTimer();

        // 選択状態リセット
        ResetSelection();

        // 革命状態初期化
        revolutionStateInitialized = false;
        CheckRevolutionState();

        // ボタン透明度を初期化
        if (highButtonCanvasGroup != null)
            highButtonCanvasGroup.alpha = 1f;

        if (lowButtonCanvasGroup != null)
            lowButtonCanvasGroup.alpha = 1f;

        // カウントダウン開始
        countdownManager.StartCountdown(BeginGameplay);

        Debug.Log("カウントダウン開始！");
    }

    // =========================
    // カウントダウン終了後
    // =========================

    private void BeginGameplay()
    {
        if (gameEnded)
            return;

        isWaitingForCountdown = false;

        Debug.Log("ゲームスタート！");

        // 最初のカードを表示
        ShowFirstCard();

        if (gameEnded)
            return;

        timerManager.StartTimer();
    }

    // =========================
    // 最初のカード
    // =========================

    private void ShowFirstCard()
    {
        currentCard = deck.DrawCard();

        UpdateRemainingCards();

        if (currentCard == null)
        {
            FinishGame();
            return;
        }

        DisplayCard(currentCard);

        Debug.Log($"最初のカード：{currentCard.suit} {currentCard.number}");
    }

    // =========================
    // カード表示
    // =========================

    private void DisplayCard(HighLowDeck.CardData card)
    {
        if (card == null || card.image == null)
        {
            Debug.LogError("カードデータまたは画像がありません");
            return;
        }

        if (backImage == null)
        {
            Debug.LogError("カード裏面画像が設定されていません");
            return;
        }

        if (currentCardObject != null)
            Destroy(currentCardObject);

        currentCardObject = Instantiate(cardPrefab, cardArea);

        RectTransform rect =
            currentCardObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 100f);
        rect.sizeDelta = new Vector2(210f, 350f);
        rect.localScale = Vector3.one;

        HighLowCardView cardView =
            currentCardObject.GetComponent<HighLowCardView>();

        if (cardView == null)
        {
            Debug.LogError("HighLowCardViewがPrefabにありません");
            return;
        }

        cardView.Setup(card.image, backImage);

        SetButtonsInteractable(false);

        cardView.Flip();

        StartCoroutine(WaitForFlip(cardView));
    }

    private void HandleBothPlayersFinished()
    {
        if (turnManager == null)
            return;

        if (!turnManager.BothPlayersPredicted())
            return;

        // 現在の予想処理はSelectPrediction内で実行
    }

    private IEnumerator WaitForFlip(HighLowCardView cardView)
    {
        while (cardView != null && cardView.IsFlipping)
        {
            yield return null;
        }

        if (currentCardObject != null &&
            currentCardObject.GetComponent<HighLowCardView>() == cardView)
        {
            RefreshPredictionButtons();
        }
    }

    // =========================
    // HIGH・LOWボタン
    // =========================

    public void RefreshPredictionButtons()
    {
        HighLowCardView cardView =
            currentCardObject != null
            ? currentCardObject.GetComponent<HighLowCardView>()
            : null;

        bool canSelect =
            !gameEnded &&
            !isWaitingForCountdown &&
            cardView != null &&
            !cardView.IsFlipping &&
            currentPrediction == Prediction.None;

        SetButtonsInteractable(canSelect);
    }

    private void SetButtonsInteractable(bool value)
    {
        bool highAllowed = true;
        bool lowAllowed = true;

        if (abilityManager != null && turnManager != null)
        {
            highAllowed = !abilityManager.IsPredictionBlocked(
                turnManager.CurrentPlayer,
                Prediction.High
            );

            lowAllowed = !abilityManager.IsPredictionBlocked(
                turnManager.CurrentPlayer,
                Prediction.Low
            );
        }

        if (highButton != null)
            highButton.interactable = value && highAllowed;

        if (lowButton != null)
            lowButton.interactable = value && lowAllowed;
    }

    private void OnHighButtonClicked()
    {
        SelectPrediction(Prediction.High);
    }

    private void OnLowButtonClicked()
    {
        SelectPrediction(Prediction.Low);
    }

    private void SelectPrediction(Prediction prediction)
    {
        if (gameEnded || isWaitingForCountdown)
            return;

        HighLowCardView cardView =
            currentCardObject != null
            ? currentCardObject.GetComponent<HighLowCardView>()
            : null;

        if (cardView == null || cardView.IsFlipping)
            return;

        if (currentPrediction != Prediction.None)
            return;

        if (turnManager.BothPlayersPredicted())
            return;

        int predictingPlayer = turnManager.CurrentPlayer;

        if (abilityManager != null &&
            abilityManager.IsPredictionBlocked(
                predictingPlayer,
                prediction))
        {
            Debug.Log("この予想は妨害されています！");
            return;
        }

        currentPrediction = prediction;

        // 押したHIGHまたはLOWボタンだけ透明にする
        PlayButtonFlash(prediction);

        Debug.Log($"PLAYER {predictingPlayer} の予想：{prediction}");

        turnManager.SetPrediction(prediction);

        if (abilityManager != null)
        {
            abilityManager.OnPredictionMade(predictingPlayer);
            abilityManager.RefreshAbilityButtons();
        }

        if (turnManager.BothPlayersPredicted())
        {
            Debug.Log("2人の予想が完了しました");

            Debug.Log($"P1：{turnManager.Player1Prediction}");
            Debug.Log($"P2：{turnManager.Player2Prediction}");

            ShowNextCard();

            if (gameEnded)
                return;

            turnManager.NextRound();

            ResetSelection();
        }
        else
        {
            currentPrediction = Prediction.None;

            RefreshPredictionButtons();
        }
    }

    // =========================
    // 次のカード
    // =========================

    private void ShowNextCard()
    {
        previousCard = currentCard;

        HighLowDeck.CardData nextCard = deck.DrawCard();

        UpdateRemainingCards();

        if (nextCard == null)
        {
            Debug.Log("デッキがなくなりました");

            FinishGame();
            return;
        }

        CheckPredictions(nextCard);

        currentCard = nextCard;

        DisplayCard(currentCard);

        Debug.Log($"次のカード：{currentCard.suit} {currentCard.number}");
    }

    // =========================
    // 正解判定・ポイント計算
    // =========================



    private void CheckPredictions(HighLowDeck.CardData nextCard)
    {
        int oldNumber = previousCard.number;
        int newNumber = nextCard.number;

        Debug.Log($"前のカード：{oldNumber}");
        Debug.Log($"次のカード：{newNumber}");

        Prediction correctPrediction;

        // 同じ数字ならHIGHを正解にする
        if (newNumber == oldNumber)
        {
            correctPrediction = Prediction.High;
            Debug.Log("同じ数字！HIGHが正解！");
        }
        else
        {
            correctPrediction =
                newNumber > oldNumber
                ? Prediction.High
                : Prediction.Low;
        }

        // 革命状態を判定
        bool revolutionWasActive =
            abilityManager != null &&
            abilityManager.ShouldReverseHighLow;

        if (revolutionWasActive)
        {
            correctPrediction =
                correctPrediction == Prediction.High
                ? Prediction.Low
                : Prediction.High;

            Debug.Log("【革命発動中】HIGHとLOWの判定が逆転！");
        }

        Debug.Log($"正解は：{correctPrediction}");

        // =========================
        // PLAYER 1
        // =========================

        bool player1Correct =
            turnManager.Player1Prediction == correctPrediction;

        if (abilityManager != null &&
            abilityManager.IsDoubleUpActive(1))
        {
            if (player1Correct)
            {
                scoreManager.AddPlayer1Score(2);

                if (uiManager != null)
                    uiManager.ShowScoreChange(1, 2);

                Debug.Log("PLAYER 1 ダブルアップ成功！ +2ポイント");
            }
            else
            {
                scoreManager.AddPlayer1Score(-2);

                if (uiManager != null)
                    uiManager.ShowScoreChange(1, -2);

                Debug.Log("PLAYER 1 ダブルアップ失敗！ -2ポイント");
            }

            abilityManager.ShowDoubleUpResultEffect(1, player1Correct);
            abilityManager.ClearDoubleUp(1);
        }
        else
        {
            if (player1Correct)
            {
                scoreManager.AddPlayer1Score(1);

                if (uiManager != null)
                    uiManager.ShowScoreChange(1, 1);

                Debug.Log("PLAYER 1 正解！ +1ポイント");
            }
            else
            {
                Debug.Log("PLAYER 1 不正解");
            }
        }

        // =========================
        // PLAYER 2
        // =========================

        bool player2Correct =
            turnManager.Player2Prediction == correctPrediction;

        if (abilityManager != null &&
            abilityManager.IsDoubleUpActive(2))
        {
            if (player2Correct)
            {
                scoreManager.AddPlayer2Score(2);

                if (uiManager != null)
                    uiManager.ShowScoreChange(2, 2);

                Debug.Log("PLAYER 2 ダブルアップ成功！ +2ポイント");
            }
            else
            {
                scoreManager.AddPlayer2Score(-2);

                if (uiManager != null)
                    uiManager.ShowScoreChange(2, -2);

                Debug.Log("PLAYER 2 ダブルアップ失敗！ -2ポイント");
            }

            abilityManager.ShowDoubleUpResultEffect(2, player2Correct);
            abilityManager.ClearDoubleUp(2);
        }
        else
        {
            if (player2Correct)
            {
                scoreManager.AddPlayer2Score(1);

                if (uiManager != null)
                    uiManager.ShowScoreChange(2, 1);

                Debug.Log("PLAYER 2 正解！ +1ポイント");
            }
            else
            {
                Debug.Log("PLAYER 2 不正解");
            }
        }

        // 革命返しを反映
        if (abilityManager != null)
        {
            abilityManager.OnPredictionsResolved();
        }

        Debug.Log("2人分の得点計算が完了しました。");
    }



    // =========================
    // 革命背景管理
    // =========================

    private void CheckRevolutionState()
    {
        if (uiManager == null || abilityManager == null)
            return;

        bool currentRevolutionState =
            abilityManager.ShouldReverseHighLow;

        if (!revolutionStateInitialized ||
            lastRevolutionState != currentRevolutionState)
        {
            lastRevolutionState = currentRevolutionState;
            revolutionStateInitialized = true;

            uiManager.SetRevolutionBackground(
                currentRevolutionState
            );

            if (currentRevolutionState)
            {
                Debug.Log("革命開始！背景を群青色に変更");
            }
            else
            {
                Debug.Log("革命終了！背景を通常色に戻しました");
            }
        }
    }

    // =========================
    // ゲーム終了・リザルト
    // =========================

    private void FinishGame()
    {
        // 二重実行防止
        if (gameEnded)
            return;

        gameEnded = true;
        isWaitingForCountdown = false;

        Debug.Log("ゲーム終了！リザルト画面へ移動します");

        // タイマー停止
        if (timerManager != null)
            timerManager.StopTimer();

        // ボタン無効化
        if (highButton != null)
            highButton.interactable = false;

        if (lowButton != null)
            lowButton.interactable = false;

        // 最終スコア取得
        int player1Score = scoreManager.Player1Score;
        int player2Score = scoreManager.Player2Score;

        // 結果データ保存
        GameResultData.PlayerCount = 2;

        GameResultData.Scores = new int[]
        {
            player1Score,
            player2Score
        };

        // 勝者判定
        if (player1Score > player2Score)
        {
            GameResultData.Winners = new int[] { 1 };
        }
        else if (player2Score > player1Score)
        {
            GameResultData.Winners = new int[] { 2 };
        }
        else
        {
            GameResultData.Winners = new int[] { 1, 2 };
        }

        Debug.Log($"P1最終スコア：{player1Score}");
        Debug.Log($"P2最終スコア：{player2Score}");

        // リザルトシーンへ移動
        SceneManager.LoadScene(resultSceneName);
    }

    // =========================
    // その他
    // =========================

    private void ResetSelection()
    {
        currentPrediction = Prediction.None;

        RefreshPredictionButtons();
    }

    private void UpdateRemainingCards()
    {
        if (remainingCardsText != null && deck != null)
        {
            remainingCardsText.text =
                "残 : " + deck.RemainingCards + "枚";
        }
    }
}
