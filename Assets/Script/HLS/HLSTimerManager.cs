
using System;
using TMPro;
using UnityEngine;

public class HLSTimerManager : MonoBehaviour
{
    [Header("タイマー表示")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("試合時間（秒）")]
    [SerializeField] private float gameTimeLimit = 60f;

    private float remainingTime;
    private bool isRunning;

    public event Action OnTimeUp;

    public float RemainingTime => remainingTime;
    public bool IsRunning => isRunning;

    public void Initialize()
    {
        remainingTime = gameTimeLimit;
        isRunning = false;

        UpdateTimerUI();
    }

    public void StartTimer()
    {
        remainingTime = gameTimeLimit;
        isRunning = true;

        UpdateTimerUI();

        Debug.Log("タイマー開始！");
    }

    private void Update()
    {
        if (!isRunning)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isRunning = false;

            UpdateTimerUI();

            Debug.Log("制限時間終了！");

            OnTimeUp?.Invoke();

            return;
        }

        UpdateTimerUI();
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    private void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(remainingTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text =
            $"{minutes:00}:{remainingSeconds:00}";
    }
}
