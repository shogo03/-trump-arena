
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameExplanationManager : MonoBehaviour
{
    [System.Serializable]
    public class GameExplanationData
    {
        public string gameTitle;
        public Sprite explanationImage;
        [TextArea(3, 5)]
        public string operationText;
        [TextArea(3, 5)]
        public string descriptionText;
        public string nextSceneName;
    }

    [Header("ゲームごとの説明")]
    [SerializeField] private GameExplanationData[] gameData;

    [Header("表示UI")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Image explanationImage;
    [SerializeField] private TextMeshProUGUI operationText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    [Header("準備完了UI")]
    [SerializeField] private TextMeshProUGUI[] playerReadyTexts;

    private bool[] readyPlayers = new bool[4];
    private string nextSceneName;

    private void Start()
    {
        ShowExplanation(0);
    }

    public void ShowExplanation(int index)
    {
        if (index < 0 || index >= gameData.Length)
            return;

        GameExplanationData data = gameData[index];

        titleText.text = data.gameTitle;
        explanationImage.sprite = data.explanationImage;
        operationText.text = data.operationText;
        descriptionText.text = data.descriptionText;

        nextSceneName = data.nextSceneName;

        for (int i = 0; i < 4; i++)
        {
            readyPlayers[i] =
                GameSettings.IsActive == null ||
                i >= GameSettings.IsActive.Length ||
                !GameSettings.IsActive[i];

            UpdateReadyUI(i);
        }
    }

    private void Update()
    {
        if (Gamepad.all.Count == 0)
            return;

        for (int i = 0; i < 4; i++)
        {
            if (!IsActivePlayer(i) || readyPlayers[i])
                continue;

            if (i >= Gamepad.all.Count)
                continue;

            Gamepad pad = Gamepad.all[i];

            if (pad != null && pad.buttonSouth.wasPressedThisFrame)
            {
                readyPlayers[i] = true;
                UpdateReadyUI(i);

                Debug.Log($"P{i + 1} 準備OK！");
            }
        }

        CheckAllReady();
    }

    private bool IsActivePlayer(int index)
    {
        return GameSettings.IsActive != null &&
               index < GameSettings.IsActive.Length &&
               GameSettings.IsActive[index];
    }

    private void UpdateReadyUI(int index)
    {
        if (playerReadyTexts == null ||
            index >= playerReadyTexts.Length ||
            playerReadyTexts[index] == null)
            return;

        playerReadyTexts[index].text =
            IsActivePlayer(index)
            ? (readyPlayers[index] ? "準備OK！" : "待機中...")
            : "不参加";
    }

    private void CheckAllReady()
    {
        for (int i = 0; i < 4; i++)
        {
            if (IsActivePlayer(i) && !readyPlayers[i])
                return;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
