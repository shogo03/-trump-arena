
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HLSManager : MonoBehaviour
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

    [Header("スコア管理")]
    [SerializeField] private HLSScoreManager scoreManager;

    [Header("HP管理")]
    [SerializeField] private HLSHPManager hpManager;

    [Header("タイマー管理")]
    [SerializeField] private HLSTimerManager timerManager;

    [Header("カウントダウン管理")]
    [SerializeField] private CountdownManager countdownManager;

    [Header("残り枚数表示")]
    [SerializeField] private TextMeshProUGUI remainingCardsText;

    [Header("リザルト")]
    [SerializeField] private string resultSceneName = "HLSResult";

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

    private bool gameEnded = false;
    private bool isWaitingForCountdown = false;
    private bool isResolving = false;

    private void Start()
    {
        if (highButton != null)
        {
            highButton.onClick.AddListener(OnHighButtonClicked);

            highButtonCanvasGroup =
                highButton.GetComponent<CanvasGroup>();

            if (highButtonCanvasGroup == null)
                highButtonCanvasGroup =
                    highButton.gameObject.AddComponent<CanvasGroup>();
        }

        if (lowButton != null)
        {
            lowButton.onClick.AddListener(OnLowButtonClicked);

            lowButtonCanvasGroup =
                lowButton.GetComponent<CanvasGroup>();

            if (lowButtonCanvasGroup == null)
                lowButtonCanvasGroup =
                    lowButton.gameObject.AddComponent<CanvasGroup>();
        }

        if (timerManager != null)
            timerManager.OnTimeUp += OnTimeUp;

        StartGame();
    }

    private void OnDestroy()
    {
        if (highButton != null)
            highButton.onClick.RemoveListener(OnHighButtonClicked);

        if (lowButton != null)
            lowButton.onClick.RemoveListener(OnLowButtonClicked);

        if (timerManager != null)
            timerManager.OnTimeUp -= OnTimeUp;
    }

    // ボタン押下演出
    private void PlayButtonFlash(Prediction prediction)
    {
        if (prediction == Prediction.High)
        {
            if (highButtonCanvasGroup == null)
                return;

            if (highFlashCoroutine != null)
                StopCoroutine(highFlashCoroutine);

            highFlashCoroutine =
                StartCoroutine(
                    FlashPredictionButton(highButtonCanvasGroup, true));
        }
        else if (prediction == Prediction.Low)
        {
            if (lowButtonCanvasGroup == null)
                return;

            if (lowFlashCoroutine != null)
                StopCoroutine(lowFlashCoroutine);

            lowFlashCoroutine =
                StartCoroutine(
                    FlashPredictionButton(lowButtonCanvasGroup, false));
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

    // ゲーム開始
    public void StartGame()
    {
        gameEnded = false;
        isWaitingForCountdown = true;
        isResolving = false;

        if (deck == null ||
            scoreManager == null ||
            hpManager == null ||
            timerManager == null ||
            countdownManager == null)
        {
            Debug.LogError("HLSManagerの参照が不足しています！");
            return;
        }

        if (currentCardObject != null)
        {
            Destroy(currentCardObject);
            currentCardObject = null;
        }

        currentCard = null;
        previousCard = null;

        currentPrediction = Prediction.None;

        SetButtonsInteractable(false);

        deck.CreateDeck();

        scoreManager.Initialize();

        // HPを3に戻す
        hpManager.Initialize();

        timerManager.StopTimer();
        timerManager.Initialize();

        if (highButtonCanvasGroup != null)
            highButtonCanvasGroup.alpha = 1f;

        if (lowButtonCanvasGroup != null)
            lowButtonCanvasGroup.alpha = 1f;

        UpdateRemainingCards();

        countdownManager.StartCountdown(BeginGameplay);

        Debug.Log("1人プレイ：カウントダウン開始！");
    }

    // カウントダウン終了
    private void BeginGameplay()
    {
        if (gameEnded)
            return;

        isWaitingForCountdown = false;

        timerManager.StartTimer();

        Debug.Log("ゲームスタート！タイマー開始！");

        ShowFirstCard();
    }

    // 最初のカード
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

        Debug.Log(
            $"最初のカード：{currentCard.suit} {currentCard.number}");
    }

    // カード表示
    private void DisplayCard(HighLowDeck.CardData card)
    {
        if (card == null || card.image == null)
        {
            Debug.LogError("カードデータまたは画像がありません");
            FinishGame();
            return;
        }

        if (backImage == null || cardPrefab == null || cardArea == null)
        {
            Debug.LogError("カード表示の設定が不足しています");
            FinishGame();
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
            FinishGame();
            return;
        }

        cardView.Setup(card.image, backImage);

        SetButtonsInteractable(false);

        cardView.Flip();

        StartCoroutine(WaitForFlip(cardView));
    }

    private IEnumerator WaitForFlip(HighLowCardView cardView)
    {
        while (cardView != null && cardView.IsFlipping)
            yield return null;

        if (gameEnded || isResolving)
            yield break;

        if (currentCardObject != null &&
            currentCardObject.GetComponent<HighLowCardView>() == cardView)
        {
            RefreshPredictionButtons();
        }
    }

    // HIGH・LOWボタン
    public void RefreshPredictionButtons()
    {
        HighLowCardView cardView =
            currentCardObject != null
            ? currentCardObject.GetComponent<HighLowCardView>()
            : null;

        bool canSelect =
            !gameEnded &&
            !isWaitingForCountdown &&
            !isResolving &&
            cardView != null &&
            !cardView.IsFlipping &&
            currentPrediction == Prediction.None;

        SetButtonsInteractable(canSelect);
    }

    private void SetButtonsInteractable(bool value)
    {
        if (highButton != null)
            highButton.interactable = value;

        if (lowButton != null)
            lowButton.interactable = value;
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
        if (gameEnded ||
            isWaitingForCountdown ||
            isResolving ||
            currentPrediction != Prediction.None)
            return;

        HighLowCardView cardView =
            currentCardObject != null
            ? currentCardObject.GetComponent<HighLowCardView>()
            : null;

        if (cardView == null || cardView.IsFlipping)
            return;

        currentPrediction = prediction;
        isResolving = true;

        PlayButtonFlash(prediction);

        SetButtonsInteractable(false);

        Debug.Log($"予想：{prediction}");

        ShowNextCard();
    }

    // 次のカード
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

        bool isCorrect = CheckPrediction(nextCard);

        currentCard = nextCard;

        DisplayCard(currentCard);

        Debug.Log(
            $"次のカード：{currentCard.suit} {currentCard.number}");

        if (isCorrect)
        {
            scoreManager.AddPlayer1Score(1);

            Debug.Log("正解！スコア＋1");

            currentPrediction = Prediction.None;
            isResolving = false;
        }
        else
        {
            Debug.Log("不正解！HPが1減ります");

            // カードの反転後にHPを減らす
            StartCoroutine(ResolveIncorrectAfterCardFlip());
        }
    }

    // 不正解後の処理
    private IEnumerator ResolveIncorrectAfterCardFlip()
    {
        HighLowCardView cardView =
            currentCardObject != null
            ? currentCardObject.GetComponent<HighLowCardView>()
            : null;

        while (cardView != null && cardView.IsFlipping)
            yield return null;

        if (gameEnded)
            yield break;

        // HPを1減らす
        bool isGameOver = hpManager.TakeDamage();

        Debug.Log("不正解！残りHP：" + hpManager.CurrentHP);

        // HPが0ならゲーム終了
        if (isGameOver)
        {
            Debug.Log("HPが0になりました！GAME OVER！");
            FinishGame();
            yield break;
        }

        // HPが残っていればゲーム続行
        currentPrediction = Prediction.None;
        isResolving = false;

        RefreshPredictionButtons();

        Debug.Log("HPが残っています。ゲーム続行！");
    }

    // 正解判定
    private bool CheckPrediction(HighLowDeck.CardData nextCard)
    {
        int oldNumber = previousCard.number;
        int newNumber = nextCard.number;

        Debug.Log($"前のカード：{oldNumber}");
        Debug.Log($"次のカード：{newNumber}");

        bool isCorrect;

        if (newNumber == oldNumber)
        {
            // 同じ数字ならHIGHを正解にする
            isCorrect = currentPrediction == Prediction.High;

            Debug.Log("同じ数字！HIGHが正解！");
        }
        else if (newNumber > oldNumber)
        {
            isCorrect = currentPrediction == Prediction.High;
        }
        else
        {
            isCorrect = currentPrediction == Prediction.Low;
        }

        return isCorrect;
    }

    // タイマー終了
    private void OnTimeUp()
    {
        if (gameEnded)
            return;

        Debug.Log("時間切れ！");

        FinishGame();
    }

    // ゲーム終了・リザルト
    private void FinishGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        isWaitingForCountdown = false;
        isResolving = true;

        timerManager.StopTimer();

        SetButtonsInteractable(false);

        int playerScore = scoreManager.Player1Score;

        GameResultData.PlayerCount = 1;
        GameResultData.IsSinglePlayer = true;

        GameResultData.Scores = new int[]
        {
            playerScore
        };

        Debug.Log($"最終スコア：{playerScore}");

        SceneManager.LoadScene(resultSceneName);
    }

    // 残り枚数表示
    private void UpdateRemainingCards()
    {
        if (remainingCardsText != null && deck != null)
        {
            remainingCardsText.text =
                "残 : " + deck.RemainingCards + "枚";
        }
    }
}
