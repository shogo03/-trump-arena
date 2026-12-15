
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HLUIManager : MonoBehaviour
{
    [Header("背景画像")]
    [SerializeField] private Image backgroundImage;

    [Header("背景スプライト")]
    [SerializeField] private Sprite normalBackground;
    [SerializeField] private Sprite revolutionBackground;

    [Header("革命残りターンUI")]
    [SerializeField] private GameObject revolutionPanel;
    [SerializeField] private TextMeshProUGUI revolutionRemainingTurnsText;

    [Header("プレイヤー1 能力回数")]
    [SerializeField] private TextMeshProUGUI player1DisruptCount;
    [SerializeField] private TextMeshProUGUI player1RevolutionCount;
    [SerializeField] private TextMeshProUGUI player1DoubleUpCount;

    [Header("プレイヤー2 能力回数")]
    [SerializeField] private TextMeshProUGUI player2DisruptCount;
    [SerializeField] private TextMeshProUGUI player2RevolutionCount;
    [SerializeField] private TextMeshProUGUI player2DoubleUpCount;

    private void Awake()
    {
        // ゲーム開始時は革命UIを非表示
        HideRevolutionRemainingTurns();
    }

    // 革命状態に応じて背景を変更
    public void SetRevolutionBackground(bool isRevolution)
    {
        if (backgroundImage == null) return;

        backgroundImage.sprite = isRevolution
            ? revolutionBackground
            : normalBackground;
    }

    // 革命残りターン数を表示・更新
    public void UpdateRevolutionRemainingTurns(int remainingTurns)
    {
        if (revolutionPanel == null ||
            revolutionRemainingTurnsText == null)
            return;

        revolutionPanel.SetActive(true);

        revolutionRemainingTurnsText.text =
            "残りターン：" + remainingTurns;
    }

    // 革命終了時にPanelを非表示
    public void HideRevolutionRemainingTurns()
    {
        if (revolutionPanel != null)
            revolutionPanel.SetActive(false);
    }

    // 能力使用回数を表示
    public void UpdateAbilityCount(
        int player,
        string ability,
        int remainingCount)
    {
        TextMeshProUGUI target = null;

        if (player == 1)
        {
            switch (ability)
            {
                case "Disrupt":
                    target = player1DisruptCount;
                    break;

                case "Revolution":
                    target = player1RevolutionCount;
                    break;

                case "DoubleUp":
                    target = player1DoubleUpCount;
                    break;
            }
        }
        else if (player == 2)
        {
            switch (ability)
            {
                case "Disrupt":
                    target = player2DisruptCount;
                    break;

                case "Revolution":
                    target = player2RevolutionCount;
                    break;

                case "DoubleUp":
                    target = player2DoubleUpCount;
                    break;
            }
        }

        if (target == null) return;

        target.text = "×" + remainingCount;
    }
}
