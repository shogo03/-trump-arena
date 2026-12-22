
using System.Text;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HLSResult : MonoBehaviour
{
    [Header("表示")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("今回の順位")]
    [SerializeField] private TextMeshProUGUI currentRankText;

    [Header("ランキング表示")]
    [SerializeField] private HLSRankingDisplay rankingDisplay;

    [Header("ランキングリセット確認")]
    [SerializeField] private GameObject resetConfirmPanel;
    [SerializeField] private TextMeshProUGUI resetConfirmText;

    [Header("シーン名")]
    [SerializeField] private string gameSceneName = "High&Lowsolo";
    [SerializeField] private string titleSceneName = "title";

    private bool isResetConfirmOpen = false;

    // 隠しコマンド管理
    private int secretCommandStep = 0;
    private float commandDeadline = 0f;

    private void Start()
    {
        Debug.Log("HLSResultが起動しました！");

        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);

        ShowResult();
    }

    private void Update()
    {
        if (Gamepad.current == null) return;

        Gamepad pad = Gamepad.current;

        // 確認画面表示中
        if (isResetConfirmOpen)
        {
            // Aボタン：リセット
            if (pad.buttonSouth.wasPressedThisFrame)
            {
                ConfirmReset();
            }
            // Bボタン：キャンセル
            else if (pad.buttonEast.wasPressedThisFrame)
            {
                CancelReset();
            }

            return;
        }

        // LBを押していない場合
        if (!pad.leftShoulder.isPressed)
        {
            secretCommandStep = 0;
            return;
        }

        // LB + B → X
        if (secretCommandStep == 0)
        {
            if (pad.buttonEast.wasPressedThisFrame)
            {
                secretCommandStep = 1;
                commandDeadline = Time.time + 3f;
            }
        }
        else if (secretCommandStep == 1)
        {
            if (Time.time > commandDeadline)
            {
                secretCommandStep = 0;
                return;
            }

            if (pad.buttonWest.wasPressedThisFrame)
            {
                secretCommandStep = 0;
                OpenResetConfirm();
            }
        }
    }
    private void SetRankColor(int rank)
    {
        if (currentRankText == null) return;

        switch (rank)
        {
            case 1:
                currentRankText.color = new Color32(255, 215, 0, 255);
                break;

            case 2:
                currentRankText.color = new Color32(192, 192, 192, 255);
                break;

            case 3:
                currentRankText.color = new Color32(205, 127, 50, 255);
                break;

            default:
                currentRankText.color = Color.white;
                break;
        }
    }

    private void ShowResult()
    {
        int playerCount = GameResultData.PlayerCount;
        int[] scores = GameResultData.Scores;

        if (playerCount <= 0 || scores == null || scores.Length == 0)
        {
            scoreText.text = "";

            if (currentRankText != null)
                currentRankText.text = "";

            return;
        }

        int currentScore = scores[0];

        int currentRank = HLSRankingManager.AddScore(currentScore);

        Debug.Log("今回のスコア：" + currentScore);
        Debug.Log("今回のランキング順位：" + currentRank);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"SCORE : {currentScore:00}pt");

        scoreText.text = sb.ToString();

        if (currentRankText != null)
        {
            if (currentRank >= 1 && currentRank <= 3)
                currentRankText.text = $"NEW RECORD!\n{currentRank}位";
            else
                currentRankText.text = "ランキング圏外";

            SetRankColor(currentRank);
        }

        if (rankingDisplay != null)
            rankingDisplay.UpdateRanking();
    }

    // 確認画面を開く
    private void OpenResetConfirm()
    {
        if (resetConfirmPanel == null) return;

        isResetConfirmOpen = true;
        resetConfirmPanel.SetActive(true);

        if (resetConfirmText != null)
        {
            resetConfirmText.text =
                "ランキングをリセットしますか？\n\nA：はい　B：いいえ";
        }

        Debug.Log("隠しコマンド成功！");
    }

    // リセット実行
    private void ConfirmReset()
    {
        HLSRankingManager.ResetRanking();

        isResetConfirmOpen = false;

        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);

        if (rankingDisplay != null)
            rankingDisplay.UpdateRanking();

        if (currentRankText != null)
        {
            currentRankText.text = "ランキングリセット済み";
            currentRankText.color = Color.white;
        }

        Debug.Log("ランキングをリセットしました");
    }

    // キャンセル
    private void CancelReset()
    {
        isResetConfirmOpen = false;

        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);

        Debug.Log("リセットをキャンセルしました");
    }

    // リトライ
    public void RetryGame()
    {
        Debug.Log("1人プレイ用 HLSResult が実行されました");
        SceneManager.LoadScene(gameSceneName);
    }

    // タイトルへ戻る
    public void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }
}
