
using System.Collections;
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

    [Header("スコア増減演出")]
    [SerializeField] private TextMeshProUGUI player1ScoreEffectText;
    [SerializeField] private TextMeshProUGUI player2ScoreEffectText;

    [Header("スコア演出の色")]
    [SerializeField] private Color normalPointColor = Color.green;
    [SerializeField] private Color doubleUpSuccessColor = Color.yellow;
    [SerializeField] private Color doubleUpFailureColor = Color.red;

    [Header("スコア演出設定")]
    [SerializeField] private float scoreEffectDuration = 1.2f;
    [SerializeField] private float scoreEffectFadeDuration = 0.3f;

    private Coroutine player1ScoreCoroutine;
    private Coroutine player2ScoreCoroutine;

    private void Awake()
    {
        HideRevolutionRemainingTurns();

        HideScoreEffect(player1ScoreEffectText);
        HideScoreEffect(player2ScoreEffectText);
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
            "革命ターン：" + remainingTurns;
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

    // =========================
    // スコア増減演出
    // =========================

    public void ShowScoreChange(int player, int amount)
    {
        TextMeshProUGUI targetText = null;

        if (player == 1)
            targetText = player1ScoreEffectText;
        else if (player == 2)
            targetText = player2ScoreEffectText;

        if (targetText == null)
        {
            Debug.LogWarning(
                $"PLAYER {player} のスコア演出Textが設定されていません。");
            return;
        }

        Color effectColor;

        if (amount == 1)
            effectColor = normalPointColor;
        else if (amount > 1)
            effectColor = doubleUpSuccessColor;
        else
            effectColor = doubleUpFailureColor;

        if (player == 1)
        {
            if (player1ScoreCoroutine != null)
                StopCoroutine(player1ScoreCoroutine);

            player1ScoreCoroutine =
                StartCoroutine(ScoreEffectCoroutine(
                    targetText, amount, effectColor, 1));
        }
        else
        {
            if (player2ScoreCoroutine != null)
                StopCoroutine(player2ScoreCoroutine);

            player2ScoreCoroutine =
                StartCoroutine(ScoreEffectCoroutine(
                    targetText, amount, effectColor, 2));
        }
    }

    private IEnumerator ScoreEffectCoroutine(
        TextMeshProUGUI target,
        int amount,
        Color effectColor,
        int player)
    {
        target.gameObject.SetActive(true);

        target.text = amount > 0
            ? "+" + amount
            : amount.ToString();

        target.color = effectColor;

        Color color = target.color;
        color.a = 1f;
        target.color = color;

        // 表示時間
        yield return new WaitForSecondsRealtime(
            scoreEffectDuration);

        // フェードアウト
        float time = 0f;

        while (time < scoreEffectFadeDuration)
        {
            time += Time.unscaledDeltaTime;

            float t = scoreEffectFadeDuration > 0f
                ? Mathf.Clamp01(time / scoreEffectFadeDuration)
                : 1f;

            color.a = 1f - t;
            target.color = color;

            yield return null;
        }

        HideScoreEffect(target);

        if (player == 1)
            player1ScoreCoroutine = null;
        else
            player2ScoreCoroutine = null;
    }

    private void HideScoreEffect(TextMeshProUGUI target)
    {
        if (target == null) return;

        target.text = "";

        Color color = target.color;
        color.a = 0f;
        target.color = color;

        target.gameObject.SetActive(false);
    }
}
