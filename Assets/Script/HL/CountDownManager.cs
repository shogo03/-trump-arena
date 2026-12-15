
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CountdownManager : MonoBehaviour
{
    [Header("カウントダウンUI")]
    [SerializeField] private GameObject countdownPanel;
    [SerializeField] private TextMeshProUGUI countdownText;

    [Header("ボタン操作制御")]
    [SerializeField] private CanvasGroup gameplayCanvasGroup;

    [Header("設定")]
    [SerializeField] private float countInterval = 1f;

    private bool isCountingDown = false;

    public void StartCountdown(UnityAction onComplete)
    {
        if (isCountingDown) return;

        StartCoroutine(CountdownCoroutine(onComplete));
    }

    private IEnumerator CountdownCoroutine(UnityAction onComplete)
    {
        isCountingDown = true;

        // カウントダウン中は全ボタンを操作不可にする
        if (gameplayCanvasGroup != null)
        {
            gameplayCanvasGroup.interactable = false;
            gameplayCanvasGroup.blocksRaycasts = false;
        }

        countdownPanel.SetActive(true);

        for (int i = 3; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(countInterval);
        }

        countdownText.text = "START!";
        yield return new WaitForSeconds(0.5f);

        countdownPanel.SetActive(false);

        // ゲーム開始時にボタン操作を許可
        if (gameplayCanvasGroup != null)
        {
            gameplayCanvasGroup.interactable = true;
            gameplayCanvasGroup.blocksRaycasts = true;
        }

        isCountingDown = false;

        onComplete?.Invoke();
    }
}
