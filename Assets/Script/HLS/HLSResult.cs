
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HLSResult : MonoBehaviour
{
    [Header("表示")]
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private TextMeshProUGUI scoreText;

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
        int[] winners = GameResultData.Winners;

        if (playerCount <= 0 || scores == null)
        {
            winnerText.text = "結果データがありません";
            scoreText.text = "";
            return;
        }

        // 勝者表示
        if (playerCount == 1)
        {
            winnerText.text = "GAME CLEAR!";
        }
        else if (winners != null && winners.Length >= 2)
        {
            winnerText.text = "DRAW!";
        }
        else if (winners != null && winners.Length == 1)
        {
            winnerText.text = $"{GetPlayerName(winners[0])} WIN!";
        }
        else
        {
            winnerText.text = "GAME OVER";
        }

        // ランキング作成
        List<int> ranking = new List<int>();

        for (int i = 0; i < playerCount && i < scores.Length; i++)
        {
            ranking.Add(i);
        }

        // スコアの高い順に並べる
        ranking.Sort((a, b) =>
            scores[b].CompareTo(scores[a]));

        StringBuilder sb = new StringBuilder();

        int previousScore = -1;
        int rank = 0;

        for (int i = 0; i < ranking.Count; i++)
        {
            int playerIndex = ranking[i];
            int score = scores[playerIndex];

            // 同点なら同じ順位
            if (i == 0 || score != previousScore)
            {
                rank = i + 1;
            }

            previousScore = score;

            

            // スコア表示
            sb.AppendLine(
                $" {GetPlayerName(playerIndex + 1)} : {score:00}pt"
            );

            
        }

        scoreText.text = sb.ToString();
    }

    // プレイヤー名
    private string GetPlayerName(int playerNumber)
    {
        int index = playerNumber - 1;

        return $"PLAYER {playerNumber}";
    }



    // リトライ
    public void RetryGame()
    {
        Debug.Log("1人プレイ用 HLSResult が実行されました");
        Debug.Log("移動先：" + gameSceneName);

        SceneManager.LoadScene("High&Lowsolo");
    }

    // タイトルへ戻る
    public void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }
}
