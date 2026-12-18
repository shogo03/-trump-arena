
using System.Collections.Generic;
using System.Text;
using TMPro;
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

    [Header("シーン名")]
    [SerializeField] private string gameSceneName = "High&Lowsolo";
    [SerializeField] private string titleSceneName = "title";

    private void Start()
    {
        Debug.Log("HLSResultが起動しました！");

        ShowResult();
    }

    private void ShowResult()
    {
        int playerCount = GameResultData.PlayerCount;
        int[] scores = GameResultData.Scores;

        if (playerCount <= 0 || scores == null || scores.Length == 0)
        {
            scoreText.text = "";

            if (currentRankText != null)
            {
                currentRankText.text = "";
            }

            return;
        }

        // 今回のスコア
        int currentScore = scores[0];

        // ランキング登録と順位取得
        int currentRank = HLSRankingManager.AddScore(currentScore);

        Debug.Log("今回のスコア：" + currentScore);
        Debug.Log("今回のランキング順位：" + currentRank);

        // スコア表示
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"SCORE : {currentScore:00}pt");

        scoreText.text = sb.ToString();

        // 今回の順位表示
        if (currentRankText != null)
        {
            if (currentRank >= 1 && currentRank <= 3)
            {
                currentRankText.text =
                    $"NEW RECORD!\nHISTORY RANKING {currentRank}位";
            }
            else
            {
                currentRankText.text = "ランキング圏外";
            }
        }

        // ランキング表示更新
        if (rankingDisplay != null)
        {
            rankingDisplay.UpdateRanking();
        }
    }

    // リトライ
    public void RetryGame()
    {
        Debug.Log("1人プレイ用 HLSResult が実行されました");
        Debug.Log("移動先：" + gameSceneName);

        SceneManager.LoadScene(gameSceneName);
    }

    // タイトルへ戻る
    public void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }
}
