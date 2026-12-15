
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HighLowAbilityManager : MonoBehaviour
{
    [Header("ターン管理")]
    [SerializeField] private HighLowTurnManager turnManager;

    [Header("UI管理")]
    [SerializeField] private HLUIManager uiManager;

    [Header("妨害×印")]
    [SerializeField] private TextMeshProUGUI disruptHighMark;
    [SerializeField] private TextMeshProUGUI disruptLowMark;

    [Header("妨害ボタン")]
    [SerializeField] private Button player1DisruptButton;
    [SerializeField] private Button player2DisruptButton;

    [Header("革命ボタン")]
    [SerializeField] private Button player1RevolutionButton;
    [SerializeField] private Button player2RevolutionButton;

    [Header("ダブルアップボタン")]
    [SerializeField] private Button player1DoubleupButton;
    [SerializeField] private Button player2DoubleupButton;

    [Header("使用回数")]
    [SerializeField] private int maxUses = 2;
    [SerializeField] private int maxRevolutionUses = 2;
    [SerializeField] private int maxDoubleUpUses = 3;

    [Header("革命設定")]
    [SerializeField] private int revolutionDuration = 10;

    // 妨害使用回数
    private int[] useCounts = new int[2];

    // 妨害対象
    private HLManager.Prediction[] blockedPredictions =
        new HLManager.Prediction[2];

    // 革命使用回数
    private int[] revolutionUseCounts = new int[2];

    // ダブルアップ使用回数
    private int[] doubleUpUseCounts = new int[2];

    // ダブルアップ状態
    private bool[] doubleUpActive = new bool[2];

    // 各プレイヤーの能力使用状態
    private bool[] abilityUsedThisTurn = new bool[2];

    // 革命状態
    private bool isRevolutionActive;
    private int revolutionPlayer;
    private int revolutionRemainingTurns;

    // 革命返し予約
    private bool pendingRevolutionEnd;
    private int pendingRevolutionEndPlayer;

    // ターン監視
    private int lastObservedPlayer;

    public int Player1Uses => useCounts[0];
    public int Player2Uses => useCounts[1];

    public int Player1RevolutionUses => revolutionUseCounts[0];
    public int Player2RevolutionUses => revolutionUseCounts[1];

    public int Player1DoubleUpUses => doubleUpUseCounts[0];
    public int Player2DoubleUpUses => doubleUpUseCounts[1];

    public bool IsRevolutionActive => isRevolutionActive;
    public int RevolutionRemainingTurns => revolutionRemainingTurns;

    public bool ShouldReverseHighLow => isRevolutionActive;

    private void Start()
    {
        if (player1DisruptButton != null)
            player1DisruptButton.onClick.AddListener(UseDisruptAbility);

        if (player2DisruptButton != null)
            player2DisruptButton.onClick.AddListener(UseDisruptAbility);

        if (player1RevolutionButton != null)
            player1RevolutionButton.onClick.AddListener(UseRevolutionAbility);

        if (player2RevolutionButton != null)
            player2RevolutionButton.onClick.AddListener(UseRevolutionAbility);

        if (player1DoubleupButton != null)
            player1DoubleupButton.onClick.AddListener(DoubleupAbility);

        if (player2DoubleupButton != null)
            player2DoubleupButton.onClick.AddListener(DoubleupAbility);

        if (turnManager != null)
            lastObservedPlayer = turnManager.CurrentPlayer;

        // 最初は×印を非表示
        if (disruptHighMark != null)
            disruptHighMark.gameObject.SetActive(false);

        if (disruptLowMark != null)
            disruptLowMark.gameObject.SetActive(false);

        RefreshAbilityButtons();
    }

    private void Update()
    {
        if (turnManager == null)
            return;

        int currentPlayer = turnManager.CurrentPlayer;

        if (currentPlayer != lastObservedPlayer)
        {
            lastObservedPlayer = currentPlayer;

            // プレイヤーが変わったら妨害×印を更新
            RefreshDisruptMarks();

            if (isRevolutionActive && !pendingRevolutionEnd)
            {
                revolutionRemainingTurns--;

                Debug.Log($"革命残りターン：{revolutionRemainingTurns}");

                // 残りターン表示を更新
                if (revolutionRemainingTurns > 0)
                {
                    if (uiManager != null)
                    {
                        uiManager.UpdateRevolutionRemainingTurns(
                            revolutionRemainingTurns);
                    }
                }

                if (revolutionRemainingTurns <= 0)
                    EndRevolution();
            }

            RefreshAbilityButtons();
        }
    }

    private void OnDestroy()
    {
        if (player1DisruptButton != null)
            player1DisruptButton.onClick.RemoveListener(UseDisruptAbility);

        if (player2DisruptButton != null)
            player2DisruptButton.onClick.RemoveListener(UseDisruptAbility);

        if (player1RevolutionButton != null)
            player1RevolutionButton.onClick.RemoveListener(UseRevolutionAbility);

        if (player2RevolutionButton != null)
            player2RevolutionButton.onClick.RemoveListener(UseRevolutionAbility);

        if (player1DoubleupButton != null)
            player1DoubleupButton.onClick.RemoveListener(DoubleupAbility);

        if (player2DoubleupButton != null)
            player2DoubleupButton.onClick.RemoveListener(DoubleupAbility);
    }

    // =========================
    // 妨害×印の表示更新
    // =========================

    private void RefreshDisruptMarks()
    {
        if (turnManager == null)
            return;

        int currentPlayer = turnManager.CurrentPlayer;

        if (currentPlayer < 1 || currentPlayer > 2)
            return;

        HLManager.Prediction blocked =
            blockedPredictions[currentPlayer - 1];

        if (disruptHighMark != null)
        {
            disruptHighMark.gameObject.SetActive(
                blocked == HLManager.Prediction.High
            );
        }

        if (disruptLowMark != null)
        {
            disruptLowMark.gameObject.SetActive(
                blocked == HLManager.Prediction.Low
            );
        }
    }

    // =========================
    // 初期化
    // =========================

    public void Initialize()
    {
        useCounts[0] = 0;
        useCounts[1] = 0;

        revolutionUseCounts[0] = 0;
        revolutionUseCounts[1] = 0;

        doubleUpUseCounts[0] = 0;
        doubleUpUseCounts[1] = 0;

        doubleUpActive[0] = false;
        doubleUpActive[1] = false;

        abilityUsedThisTurn[0] = false;
        abilityUsedThisTurn[1] = false;

        blockedPredictions[0] = HLManager.Prediction.None;
        blockedPredictions[1] = HLManager.Prediction.None;

        isRevolutionActive = false;
        revolutionPlayer = 0;
        revolutionRemainingTurns = 0;

        pendingRevolutionEnd = false;
        pendingRevolutionEndPlayer = 0;

        if (turnManager != null)
            lastObservedPlayer = turnManager.CurrentPlayer;

        // 妨害×印を非表示
        if (disruptHighMark != null)
            disruptHighMark.gameObject.SetActive(false);

        if (disruptLowMark != null)
            disruptLowMark.gameObject.SetActive(false);

        // 革命UIを初期状態に戻す
        if (uiManager != null)
        {
            uiManager.SetRevolutionBackground(false);
            uiManager.HideRevolutionRemainingTurns();
        }

        RefreshAbilityButtons();

        Debug.Log("能力を初期化しました。");
    }

    // =========================
    // 能力使用チェック
    // =========================

    private bool CanUseAbility(int player)
    {
        if (player < 1 || player > 2)
            return false;

        if (turnManager == null)
            return false;

        int index = player - 1;

        if (turnManager.CurrentPlayer != player)
            return false;

        if (abilityUsedThisTurn[index])
            return false;

        if (turnManager.GetPrediction(player) != HLManager.Prediction.None)
            return false;

        return true;
    }

    private void ConsumeAbility(int player)
    {
        abilityUsedThisTurn[player - 1] = true;
        RefreshAbilityButtons();
    }

    // =========================
    // 妨害能力
    // =========================

    public void UseDisruptAbility()
    {
        if (turnManager == null)
            return;

        int currentPlayer = turnManager.CurrentPlayer;

        if (!CanUseAbility(currentPlayer))
            return;

        int index = currentPlayer - 1;

        if (useCounts[index] >= maxUses)
            return;

        int targetPlayer = currentPlayer == 1 ? 2 : 1;

        HLManager.Prediction randomPrediction =
            Random.value < 0.5f
            ? HLManager.Prediction.High
            : HLManager.Prediction.Low;

        blockedPredictions[targetPlayer - 1] = randomPrediction;

        useCounts[index]++;

        ConsumeAbility(currentPlayer);

        Debug.Log($"PLAYER {currentPlayer} が妨害能力を使用！");
        Debug.Log($"PLAYER {targetPlayer} の {randomPrediction} を禁止！");
        Debug.Log($"妨害残り回数：{maxUses - useCounts[index]}");

        // 現在のプレイヤーに合わせて×印を更新
        RefreshDisruptMarks();

        FindAnyObjectByType<HLManager>()?.RefreshPredictionButtons();
    }

    public bool IsPredictionBlocked(
        int playerNumber,
        HLManager.Prediction prediction)
    {
        if (playerNumber < 1 || playerNumber > 2)
            return false;

        return blockedPredictions[playerNumber - 1] == prediction;
    }

    public void OnPredictionMade(int playerNumber)
    {
        if (playerNumber < 1 || playerNumber > 2)
            return;

        int index = playerNumber - 1;

        if (blockedPredictions[index] == HLManager.Prediction.None)
            return;

        blockedPredictions[index] = HLManager.Prediction.None;

        // 妨害解除後に×印を更新
        RefreshDisruptMarks();

        RefreshAbilityButtons();

        FindAnyObjectByType<HLManager>()?.RefreshPredictionButtons();

        Debug.Log($"PLAYER {playerNumber} の妨害解除！");
    }

    // =========================
    // 革命能力・革命返し
    // =========================

    public void UseRevolutionAbility()
    {
        if (turnManager == null)
            return;

        int currentPlayer = turnManager.CurrentPlayer;

        if (!CanUseAbility(currentPlayer))
            return;

        int index = currentPlayer - 1;

        if (revolutionUseCounts[index] >= maxRevolutionUses)
            return;

        // 革命中の場合
        if (isRevolutionActive)
        {
            // 革命を発動した本人は解除できない
            if (currentPlayer == revolutionPlayer)
                return;

            // すでに革命返しが予約されている
            if (pendingRevolutionEnd)
                return;

            revolutionUseCounts[index]++;

            ConsumeAbility(currentPlayer);

            pendingRevolutionEnd = true;
            pendingRevolutionEndPlayer = currentPlayer;

            Debug.Log($"PLAYER {currentPlayer} が革命返しを使用！");
            Debug.Log("両プレイヤーの予想と得点計算が終わるまで革命を維持します。");
            Debug.Log($"革命返し残り使用回数：{maxRevolutionUses - revolutionUseCounts[index]}");

            RefreshAbilityButtons();

            return;
        }

        // 通常状態から革命を発動
        revolutionUseCounts[index]++;

        isRevolutionActive = true;
        revolutionPlayer = currentPlayer;
        revolutionRemainingTurns = revolutionDuration;

        ConsumeAbility(currentPlayer);

        // 革命UIを表示
        if (uiManager != null)
        {
            uiManager.SetRevolutionBackground(true);

            uiManager.UpdateRevolutionRemainingTurns(
                revolutionRemainingTurns);
        }

        Debug.Log($"PLAYER {currentPlayer} が革命を発動！");
        Debug.Log("HIGHとLOWの判定が逆転！");
        Debug.Log($"革命残りターン：{revolutionRemainingTurns}");
        Debug.Log($"革命残り使用回数：{maxRevolutionUses - revolutionUseCounts[index]}");

        FindAnyObjectByType<HLManager>()?.RefreshPredictionButtons();
    }

    // =========================
    // 2人の予想結果が処理された後
    // =========================

    public void OnPredictionsResolved()
    {
        abilityUsedThisTurn[0] = false;
        abilityUsedThisTurn[1] = false;

        if (pendingRevolutionEnd)
        {
            Debug.Log($"PLAYER {pendingRevolutionEndPlayer} の革命返しを反映！");

            EndRevolution();
        }

        RefreshAbilityButtons();
    }

    // =========================
    // 革命終了
    // =========================

    private void EndRevolution()
    {
        isRevolutionActive = false;
        revolutionPlayer = 0;
        revolutionRemainingTurns = 0;

        pendingRevolutionEnd = false;
        pendingRevolutionEndPlayer = 0;

        // 革命UIを非表示にして背景を戻す
        if (uiManager != null)
        {
            uiManager.SetRevolutionBackground(false);
            uiManager.HideRevolutionRemainingTurns();
        }

        Debug.Log("革命終了！通常の判定に戻りました。");

        RefreshAbilityButtons();

        FindAnyObjectByType<HLManager>()?.RefreshPredictionButtons();
    }

    // =========================
    // ダブルアップ
    // =========================

    private void DoubleupAbility()
    {
        if (turnManager == null)
            return;

        int currentPlayer = turnManager.CurrentPlayer;

        if (!CanUseAbility(currentPlayer))
            return;

        int index = currentPlayer - 1;

        if (doubleUpUseCounts[index] >= maxDoubleUpUses)
            return;

        doubleUpActive[index] = true;
        doubleUpUseCounts[index]++;

        ConsumeAbility(currentPlayer);

        Debug.Log($"PLAYER {currentPlayer} がダブルアップを発動！");
        Debug.Log($"残り使用回数：{maxDoubleUpUses - doubleUpUseCounts[index]}");
    }

    public bool IsDoubleUpActive(int player)
    {
        if (player < 1 || player > 2)
            return false;

        return doubleUpActive[player - 1];
    }

    public void ClearDoubleUp(int player)
    {
        if (player < 1 || player > 2)
            return;

        doubleUpActive[player - 1] = false;
    }

    // =========================
    // 能力使用回数表示更新
    // =========================

    private void RefreshAbilityCountDisplay()
    {
        if (uiManager == null)
            return;

        // プレイヤー1
        uiManager.UpdateAbilityCount(
            1, "Disrupt",
            maxUses - useCounts[0]);

        uiManager.UpdateAbilityCount(
            1, "Revolution",
            maxRevolutionUses - revolutionUseCounts[0]);

        uiManager.UpdateAbilityCount(
            1, "DoubleUp",
            maxDoubleUpUses - doubleUpUseCounts[0]);

        // プレイヤー2
        uiManager.UpdateAbilityCount(
            2, "Disrupt",
            maxUses - useCounts[1]);

        uiManager.UpdateAbilityCount(
            2, "Revolution",
            maxRevolutionUses - revolutionUseCounts[1]);

        uiManager.UpdateAbilityCount(
            2, "DoubleUp",
            maxDoubleUpUses - doubleUpUseCounts[1]);
    }

    // =========================
    // ボタン更新
    // =========================

    public void RefreshAbilityButtons()
    {
        // 能力回数表示を更新
        RefreshAbilityCountDisplay();

        if (turnManager == null)
            return;

        int currentPlayer = turnManager.CurrentPlayer;

        bool validPlayer = currentPlayer >= 1 && currentPlayer <= 2;

        bool canUse = validPlayer && CanUseAbility(currentPlayer);

        if (player1DisruptButton != null)
        {
            player1DisruptButton.interactable =
                currentPlayer == 1 &&
                useCounts[0] < maxUses &&
                canUse;
        }

        if (player2DisruptButton != null)
        {
            player2DisruptButton.interactable =
                currentPlayer == 2 &&
                useCounts[1] < maxUses &&
                canUse;
        }

        if (player1RevolutionButton != null)
        {
            player1RevolutionButton.interactable =
                currentPlayer == 1 &&
                revolutionUseCounts[0] < maxRevolutionUses &&
                canUse &&
                (!isRevolutionActive || revolutionPlayer != 1) &&
                !pendingRevolutionEnd;
        }

        if (player2RevolutionButton != null)
        {
            player2RevolutionButton.interactable =
                currentPlayer == 2 &&
                revolutionUseCounts[1] < maxRevolutionUses &&
                canUse &&
                (!isRevolutionActive || revolutionPlayer != 2) &&
                !pendingRevolutionEnd;
        }

        if (player1DoubleupButton != null)
        {
            player1DoubleupButton.interactable =
                currentPlayer == 1 &&
                doubleUpUseCounts[0] < maxDoubleUpUses &&
                canUse;
        }

        if (player2DoubleupButton != null)
        {
            player2DoubleupButton.interactable =
                currentPlayer == 2 &&
                doubleUpUseCounts[1] < maxDoubleUpUses &&
                canUse;
        }
    }
}
