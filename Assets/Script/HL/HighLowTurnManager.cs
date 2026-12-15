using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class HighLowTurnManager : MonoBehaviour
{
    [Header("ターン表示")]
    [SerializeField] private TextMeshProUGUI playerTurnText;

    [Header("ポップアップ表示")]
    [SerializeField] private GameObject turnPopup;
    [SerializeField] private TextMeshProUGUI popupText;

    [Header("表示設定")]
    [SerializeField] private float switchDelay = 0.3f;

    [Header("カーソル管理")]
    [SerializeField] private HighLowCursorManager cursorManager;

    [Header("能力管理")]
    [SerializeField] private HighLowAbilityManager abilityManager;

    // 現在のプレイヤー
    private int currentPlayer = 1;

    private Coroutine popupCoroutine;

    // 各プレイヤーの予測
    private HLManager.Prediction player1Prediction;
    private HLManager.Prediction player2Prediction;

    // スキップしたかどうか
    private bool player1Skipped;
    private bool player2Skipped;

    public int CurrentPlayer => currentPlayer;

    public HLManager.Prediction Player1Prediction => player1Prediction;
    public HLManager.Prediction Player2Prediction => player2Prediction;

    public bool Player1Skipped => player1Skipped;
    public bool Player2Skipped => player2Skipped;

    // 両プレイヤーのターン終了イベント
    public event Action OnBothPlayersFinished;

    private void Update()
    {
        CheckSkipInput();
    }

    // Bボタン入力を確認
    private void CheckSkipInput()
    {
        if (Gamepad.all.Count < currentPlayer)
            return;

        Gamepad gamepad = Gamepad.all[currentPlayer - 1];

        if (gamepad == null)
            return;

        // Xbox B / PlayStation ○ ボタン
        if (gamepad.buttonEast.wasPressedThisFrame)
        {
            SkipTurn();
        }
    }

    // 初期化
    public void Initialize()
    {
        currentPlayer = 1;

        player1Prediction = HLManager.Prediction.None;
        player2Prediction = HLManager.Prediction.None;

        player1Skipped = false;
        player2Skipped = false;

        if (cursorManager != null)
            cursorManager.SetCurrentTurn(1);

        UpdateTurnText();
        ShowTurnPopup();
        RefreshAbilityButtons();
    }

    // 予測を設定
    public void SetPrediction(HLManager.Prediction prediction)
    {
        // 既にターン終了している場合は何もしない
        if (IsCurrentPlayerFinished())
            return;

        if (prediction == HLManager.Prediction.None)
            return;

        if (currentPlayer == 1)
        {
            player1Prediction = prediction;

            // P2に切り替え
            currentPlayer = 2;

            if (cursorManager != null)
                cursorManager.SetCurrentTurn(2);
        }
        else
        {
            player2Prediction = prediction;

            // 両プレイヤー終了
            NotifyBothPlayersFinished();
        }

        UpdateTurnText();
        ShowTurnPopup();
        RefreshAbilityButtons();
    }

    // 現在のプレイヤーがスキップ
    public void SkipTurn()
    {
        if (IsCurrentPlayerFinished())
            return;

        if (currentPlayer == 1)
        {
            player1Skipped = true;

            // P2に切り替え
            currentPlayer = 2;

            if (cursorManager != null)
                cursorManager.SetCurrentTurn(2);
        }
        else
        {
            player2Skipped = true;

            // 両プレイヤー終了
            NotifyBothPlayersFinished();
        }

        UpdateTurnText();
        ShowTurnPopup();
        RefreshAbilityButtons();
    }

    // 現在のプレイヤーが予測済み、またはスキップ済みか
    public bool IsCurrentPlayerFinished()
    {
        if (currentPlayer == 1)
        {
            return player1Prediction != HLManager.Prediction.None
                   || player1Skipped;
        }

        return player2Prediction != HLManager.Prediction.None
               || player2Skipped;
    }

    // 両プレイヤーのターンが終了したか
    public bool BothPlayersPredicted()
    {
        bool player1Finished =
            player1Prediction != HLManager.Prediction.None || player1Skipped;

        bool player2Finished =
            player2Prediction != HLManager.Prediction.None || player2Skipped;

        return player1Finished && player2Finished;
    }

    // 両プレイヤーのターン終了を通知
    private void NotifyBothPlayersFinished()
    {
        if (BothPlayersPredicted())
        {
            OnBothPlayersFinished?.Invoke();
        }
    }

    // 次のラウンドへ
    public void NextRound()
    {
        currentPlayer = 1;

        player1Prediction = HLManager.Prediction.None;
        player2Prediction = HLManager.Prediction.None;

        player1Skipped = false;
        player2Skipped = false;

        if (cursorManager != null)
            cursorManager.SetCurrentTurn(1);

        UpdateTurnText();
        ShowTurnPopup();
        RefreshAbilityButtons();
    }

    // ターン表示更新
    private void UpdateTurnText()
    {
        if (playerTurnText != null)
        {
            playerTurnText.text = "PLAYER " + currentPlayer + " TURN";

            playerTurnText.color = currentPlayer == 1
                ? Color.white
                : Color.red;
        }
    }

    // ポップアップ表示
    private void ShowTurnPopup()
    {
        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
        }

        popupCoroutine = StartCoroutine(SwitchPopup());
    }

    // 一度消してから再表示
    private IEnumerator SwitchPopup()
    {
        if (turnPopup != null)
            turnPopup.SetActive(false);

        yield return new WaitForSeconds(switchDelay);

        if (turnPopup != null && popupText != null)
        {
            popupText.text = "PLAYER " + currentPlayer + " TURN";

            popupText.color = currentPlayer == 1
                ? Color.white
                : Color.red;

            turnPopup.SetActive(true);
        }

        popupCoroutine = null;
    }

    // 能力ボタン更新
    private void RefreshAbilityButtons()
    {
        if (abilityManager != null)
        {
            abilityManager.RefreshAbilityButtons();
        }
    }

    // 指定プレイヤーの予測を取得
    public HLManager.Prediction GetPrediction(int playerNumber)
    {
        if (playerNumber == 1)
            return player1Prediction;

        if (playerNumber == 2)
            return player2Prediction;

        return HLManager.Prediction.None;
    }
}