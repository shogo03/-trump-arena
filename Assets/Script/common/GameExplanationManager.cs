
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class GameExplanationManager : MonoBehaviour
{
    // 表示するゲームの番号
    // 0 = メモリーバースト
    // 1 = ハイアンドロー
    public static int SelectedGameIndex = 0;

    [System.Serializable]
    public class GameExplanationData
    {
        public string gameTitle;

        [Header("説明動画")]
        public VideoClip explanationVideo;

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
    [SerializeField] private RawImage explanationImage;
    [SerializeField] private TextMeshProUGUI operationText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    [Header("動画設定")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("プレイヤー表示")]
    [SerializeField] private GameObject[] playerSlots;

    [Header("準備完了UI")]
    [SerializeField] private TextMeshProUGUI[] playerReadyTexts;

    private bool[] readyPlayers = new bool[4];

    // ハイアンドローの場合は2人固定
    public static bool IsHighLowMode = false;


    private string nextSceneName;
    private bool isLoadingScene;

    private void Start()
    {
        Debug.Log(
            "GameExplanationManager Start 実行！選択番号："
            + SelectedGameIndex
        );

        ShowExplanation(SelectedGameIndex);
    }

    // 説明画面表示
    public void ShowExplanation(int index)
    {
        if (gameData == null ||
            index < 0 ||
            index >= gameData.Length ||
            gameData[index] == null)
        {
            Debug.LogError("GameExplanationDataの設定を確認してください。");
            return;
        }

        GameExplanationData data = gameData[index];

        if (titleText != null)
            titleText.text = data.gameTitle;

        if (operationText != null)
            operationText.text = data.operationText;

        if (descriptionText != null)
            descriptionText.text = data.descriptionText;

        nextSceneName = data.nextSceneName;

        // VideoPlayer確認
        if (videoPlayer == null)
        {
            Debug.LogError("VideoPlayerが設定されていません。");
            return;
        }

        // RawImage確認
        if (explanationImage == null)
        {
            Debug.LogError("RawImageが設定されていません。");
            return;
        }

        // RenderTexture確認
        if (videoPlayer.targetTexture == null)
        {
            Debug.LogError(
                "VideoPlayerのTarget Textureが設定されていません。"
            );
            return;
        }

        // 説明動画確認
        if (data.explanationVideo == null)
        {
            Debug.LogError(
                "Game Dataに説明動画が設定されていません。"
            );
            return;
        }

        // 前の動画を停止
        videoPlayer.Stop();

        // 動画設定
        videoPlayer.clip = data.explanationVideo;
        videoPlayer.isLooping = true;

        // RenderTextureをRawImageに表示
        explanationImage.texture = videoPlayer.targetTexture;

        // 動画再生
        videoPlayer.Play();

        isLoadingScene = false;

        int humanCount = 0;
        int cpuCount = 0;

        // プレイヤー表示と準備状態
        for (int i = 0; i < 4; i++)
        {
            bool active = IsActivePlayer(i);
            bool cpu = IsCPUPlayer(i);

            if (active)
            {
                if (cpu)
                    cpuCount++;
                else
                    humanCount++;
            }

            // 人間プレイヤーだけ表示
            bool showPlayer = active && !cpu;

            if (playerSlots != null &&
                i < playerSlots.Length &&
                playerSlots[i] != null)
            {
                playerSlots[i].SetActive(showPlayer);
            }

            // CPUと不参加は準備済み扱い
            readyPlayers[i] = !active || cpu;

            UpdateReadyUI(i);

            Debug.Log(
                $"P{i + 1} : Active={active}, CPU={cpu}, Show={showPlayer}"
            );
        }

        Debug.Log(
            $"説明画面：{data.gameTitle} / 人間 {humanCount}人 / CPU {cpuCount}人"
        );

        if (humanCount == 0)
        {
            Debug.LogWarning(
                "人間プレイヤーがいないため開始できません。"
            );
        }
    }

    // コントローラー入力
    private void Update()
    {
        if (isLoadingScene)
            return;

        if (Gamepad.all.Count == 0)
            return;

        for (int i = 0; i < 4; i++)
        {
            if (!IsActivePlayer(i))
                continue;

            if (IsCPUPlayer(i))
                continue;

            if (readyPlayers[i])
                continue;

            if (i >= Gamepad.all.Count)
                continue;

            Gamepad pad = Gamepad.all[i];

            if (pad == null)
                continue;

            // Aボタン
            if (pad.buttonSouth.wasPressedThisFrame)
            {
                readyPlayers[i] = true;

                UpdateReadyUI(i);

                Debug.Log($"P{i + 1} 準備OK");
            }
        }

        CheckAllReady();
    }

    // 参加プレイヤー確認
    private bool IsActivePlayer(int index)
    {
        if (IsHighLowMode)
            return index < 2;

        return GameSettings.IsActive != null &&
               index < GameSettings.IsActive.Length &&
               GameSettings.IsActive[index];
    }

    private bool IsCPUPlayer(int index)
    {
        if (IsHighLowMode)
            return false;

        return GameSettings.IsCPU != null &&
               index < GameSettings.IsCPU.Length &&
               GameSettings.IsCPU[index];
    }

    // 準備状態UI更新
    private void UpdateReadyUI(int index)
    {
        if (playerReadyTexts == null ||
            index >= playerReadyTexts.Length ||
            playerReadyTexts[index] == null)
            return;

        if (!IsActivePlayer(index))
        {
            playerReadyTexts[index].text = "不参加";
            return;
        }

        if (IsCPUPlayer(index))
        {
            playerReadyTexts[index].text = "";
            return;
        }

        playerReadyTexts[index].text =
            readyPlayers[index] ? "準備OK" : "準備中";
    }

    // 全員の準備確認
    private void CheckAllReady()
    {
        int humanCount = 0;

        for (int i = 0; i < 4; i++)
        {
            if (!IsActivePlayer(i) || IsCPUPlayer(i))
                continue;

            humanCount++;

            if (!readyPlayers[i])
                return;
        }

        if (humanCount == 0)
            return;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            isLoadingScene = true;

            // 動画停止
            if (videoPlayer != null)
                videoPlayer.Stop();

            Debug.Log("人間プレイヤー全員準備完了！ゲーム開始！");

            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("次のシーン名が設定されていません！");
        }
    }
}
