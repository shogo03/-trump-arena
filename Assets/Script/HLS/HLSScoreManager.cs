
using TMPro;
using UnityEngine;

public class HLSScoreManager : MonoBehaviour
{
    [Header("スコア表示")]
    [SerializeField] private TextMeshProUGUI player1ScoreText;

    private int player1Score = 0;

    public int Player1Score => player1Score;

    // 初期化
    public void Initialize()
    {
        player1Score = 0;
        UpdateScoreUI();
    }

    // スコア加算
    public void AddPlayer1Score(int point)
    {
        player1Score += point;

        UpdateScoreUI();

        Debug.Log($"現在のスコア：{player1Score}");
    }

    // スコア表示更新
    private void UpdateScoreUI()
    {
        if (player1ScoreText != null)
        {
            player1ScoreText.text =
               "スコア : "+ player1Score + "pt";
        }
    }
}
