
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HighLowAbilityEffectUI : MonoBehaviour
{
    [Header("演出UI")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform effectRect;
    [SerializeField] private TextMeshProUGUI effectText;

    [Header("背景画像")]
    [SerializeField] private Image backgroundImage;

    [Header("背景色")]
    [SerializeField]
    private Color successColor =
        new Color(1f, 0.72f, 0.05f, 1f);

    [SerializeField]
    private Color failureColor =
        new Color(0.85f, 0.08f, 0.08f, 1f);

    [Header("文字色")]
    [SerializeField] private Color textColor = Color.white;

    [Header("表示設定")]
    [SerializeField] private float fadeDuration = 0.2f;
    [SerializeField] private float displayDuration = 1.5f;
    [SerializeField] private float startScale = 0.6f;
    [SerializeField] private float endScale = 1.2f;

    private readonly Queue<EffectData> effectQueue =
        new Queue<EffectData>();

    private Coroutine effectCoroutine;

    private struct EffectData
    {
        public string message;
        public Color backgroundColor;

        public EffectData(string message, Color backgroundColor)
        {
            this.message = message;
            this.backgroundColor = backgroundColor;
        }
    }

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (effectRect == null)
            effectRect = transform as RectTransform;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        if (effectText != null)
            effectText.text = "";
    }

    // ダブルアップ発動
    public void ShowDoubleUp()
    {
        EnqueueEffect(
            "DOUBLE UP発動!",
            new Color(0.15f, 0.15f, 0.3f, 1f)
        );
    }

    // ダブルアップ結果
    public void ShowDoubleUpResult(int player, bool isCorrect)
    {
        string message;
        Color color;

        if (isCorrect)
        {
            message = $"PLAYER {player}\n+2 POINTS!";
            color = successColor;
        }
        else
        {
            message = $"PLAYER {player}\n-2 POINTS!";
            color = failureColor;
        }

        EnqueueEffect(message, color);
    }

    private void EnqueueEffect(string message, Color color)
    {
        effectQueue.Enqueue(new EffectData(message, color));

        if (effectCoroutine == null)
            effectCoroutine = StartCoroutine(PlayEffectQueue());
    }

    private IEnumerator PlayEffectQueue()
    {
        while (effectQueue.Count > 0)
        {
            EffectData effect = effectQueue.Dequeue();

            yield return StartCoroutine(
                PlaySingleEffect(effect)
            );
        }

        effectCoroutine = null;
    }

    private IEnumerator PlaySingleEffect(EffectData effect)
    {
        if (canvasGroup == null || effectText == null)
            yield break;

        effectText.gameObject.SetActive(true);
        effectText.enabled = true;
        effectText.text = effect.message;
        effectText.color = textColor;

        if (backgroundImage != null)
            backgroundImage.color = effect.backgroundColor;

        canvasGroup.alpha = 0f;

        if (effectRect != null)
            effectRect.localScale = Vector3.one * startScale;

        // フェードイン
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;

            float t = fadeDuration > 0f
                ? Mathf.Clamp01(time / fadeDuration)
                : 1f;

            canvasGroup.alpha = t;

            if (effectRect != null)
            {
                float scale = Mathf.Lerp(startScale, endScale, t);
                effectRect.localScale = Vector3.one * scale;
            }

            yield return null;
        }

        canvasGroup.alpha = 1f;

        // 表示時間
        yield return new WaitForSecondsRealtime(displayDuration);

        // フェードアウト
        time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;

            float t = fadeDuration > 0f
                ? Mathf.Clamp01(time / fadeDuration)
                : 1f;

            canvasGroup.alpha = 1f - t;

            yield return null;
        }

        canvasGroup.alpha = 0f;
        effectText.text = "";

        if (effectRect != null)
            effectRect.localScale = Vector3.one;
    }

    public void ClearEffects()
    {
        effectQueue.Clear();

        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
            effectCoroutine = null;
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        if (effectText != null)
            effectText.text = "";
    }
}
