
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CountdownManager : MonoBehaviour
{
    [Header("カウントダウンUI")]
    [SerializeField] private GameObject countdownPanel;
    [SerializeField] private TextMeshProUGUI countdownText;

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

        countdownPanel.SetActive(true);

        for (int i = 3; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(countInterval);
        }

        countdownText.text = "START!";
        yield return new WaitForSeconds(0.5f);

        countdownPanel.SetActive(false);

        isCountingDown = false;

        onComplete?.Invoke();
    }
}
