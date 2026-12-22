
using System.Collections.Generic;
using UnityEngine;

public class HLSRankingManager : MonoBehaviour
{
    private const string RankingKey = "HighLow_Solo_Ranking";
    private const int RankingCount = 3;

    // ランキング取得
    public static List<int> GetRanking()
    {
        List<int> ranking = new List<int>();

        string data = PlayerPrefs.GetString(RankingKey, "");

        if (!string.IsNullOrEmpty(data))
        {
            string[] scores = data.Split(',');

            foreach (string score in scores)
            {
                if (int.TryParse(score, out int value))
                {
                    ranking.Add(value);
                }
            }
        }

        return ranking;
    }

    // スコア登録・今回の順位取得
    public static int AddScore(int newScore)
    {
        List<int> ranking = GetRanking();

        ranking.Add(newScore);

        // 高い順に並び替え
        ranking.Sort((a, b) => b.CompareTo(a));

        // 今回のスコアの順位
        int rank = ranking.IndexOf(newScore) + 1;

        // TOP3に入らなければ0
        if (rank > RankingCount)
        {
            rank = 0;
        }

        // TOP3だけ残す
        if (ranking.Count > RankingCount)
        {
            ranking.RemoveRange(
                RankingCount,
                ranking.Count - RankingCount
            );
        }

        // 保存
        string saveData = string.Join(",", ranking);

        PlayerPrefs.SetString(RankingKey, saveData);
        PlayerPrefs.Save();

        return rank;
    }

    // ランキングリセット
    public static void ResetRanking()
    {
        PlayerPrefs.DeleteKey(RankingKey);
        PlayerPrefs.Save();
    }
}
