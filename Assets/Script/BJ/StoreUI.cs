using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StoreUI : MonoBehaviour
{
    public GameObject storePanel;

    public BJAbilityManager abilityManager;
    public MoneyManager moneyManager;
    public BJTurnManager turnManager;
    public AbilityShopUI abilityShopUI;

    // ストアを開いている間に無効にするゲームUI
    public GameObject gameUI;

    public GameObject moneyText1;
    public GameObject moneyText2;
    public GameObject moneyText3;

    private int[] purchaseOrder;
    private int purchaseIndex = 0;

    public BJdraw bjDraw;
    public TMP_Text purchaseTurnText;

    // 能力購入ボタンを再接続
    void BindAbilityButtons()
    {
        BindButton("ability1", moneyManager.BuyBetUp);
        BindButton("ability2", moneyManager.BuyWinUp);
        BindButton("ability3", moneyManager.BuyBustGuard);
        BindButton("ability4", moneyManager.BuyRedraw);
        BindButton("ability5", moneyManager.BuyForceRedraw);
        BindButton("ability6", moneyManager.BuyDealerInfo);
    }

    // ボタンの接続処理
    void BindButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        Transform target = storePanel.transform.Find(buttonName);

        if (target == null)
        {
            Debug.LogError(buttonName + " が見つかりません！");
            return;
        }

        Button button = target.GetComponentInChildren<Button>(true);

        if (button == null)
        {
            Debug.LogError(buttonName + " にButtonがありません！");
            return;
        }

        // 古いイベントをすべて解除して再登録
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(action);

        Debug.Log(buttonName + " の再接続成功！");
    }

    public void OpenStore()
    {
        Debug.Log("OpenStore() が呼ばれました");

        if (turnManager == null)
        {
            Debug.LogError("StoreUIのTurn Managerが設定されていません！");
            return;
        }

        if (moneyManager == null)
        {
            moneyManager = MoneyManager.Instance;
        }

        if (moneyManager == null)
        {
            Debug.LogError("MoneyManagerが見つかりません！");
            return;
        }

        int player = turnManager.GetCurrentTurn();

        Debug.Log("現在のターン：" + player);

        if (player < 1 || player > 3)
        {
            Debug.LogError("ショップを開けるプレイヤーではありません！");
            return;
        }

        // ★現在ターンのプレイヤーをショップ利用者にする
        moneyManager.SetShopPlayer(player);

        // シーン読み込み後のUI参照を再設定
        moneyManager.moneyText1 = moneyText1 != null
            ? moneyText1.GetComponentInChildren<TMP_Text>(true) : null;

        moneyManager.moneyText2 = moneyText2 != null
            ? moneyText2.GetComponentInChildren<TMP_Text>(true) : null;

        moneyManager.moneyText3 = moneyText3 != null
            ? moneyText3.GetComponentInChildren<TMP_Text>(true) : null;

        // 能力ショップの参照も再設定
        moneyManager.abilityShopUI = abilityShopUI;
        moneyManager.abilityManager = abilityManager;

        if (abilityShopUI != null)
        {
            abilityShopUI.moneyManager = moneyManager;
        }

        //BindAbilityButtons();

        if (abilityShopUI != null)
        {
            abilityShopUI.moneyManager = moneyManager;
            abilityShopUI.UpdateShopImages();
        }

        // ストア表示
        storePanel.SetActive(true);

        if (gameUI != null)
            gameUI.SetActive(false);

        if (moneyText1 != null)
            moneyText1.SetActive(false);

        if (moneyText2 != null)
            moneyText2.SetActive(false);

        if (moneyText3 != null)
            moneyText3.SetActive(false);



        // ストア表示

        storePanel.SetActive(true);


        // ゲーム側UIを非表示

        if (gameUI != null)
            gameUI.SetActive(false);


        // 所持金表示も非表示

        if (moneyText1 != null)
            moneyText1.SetActive(false);

        if (moneyText2 != null)
            moneyText2.SetActive(false);

        if (moneyText3 != null)
            moneyText3.SetActive(false);
    }


    public void CloseStore()
    {
        // ストア非表示
        storePanel.SetActive(false);


        // ゲーム側UIを再表示
        if (gameUI != null)
            gameUI.SetActive(true);


        // 所持金表示も再表示
        if (moneyText1 != null)
            moneyText1.SetActive(true);

        if (moneyText2 != null)
            moneyText2.SetActive(true);

        if (moneyText3 != null)
            moneyText3.SetActive(true);
    }

    // 購入フェーズ開始
    public void StartPurchasePhase()
    {
        if (moneyManager == null)
            moneyManager = MoneyManager.Instance;

        // 通常のターン表示を消す
        if (turnManager != null)
        {
            turnManager.HideTurnText();
        }

        // 参加プレイヤーを取得
        bool[] activePlayers =
        {
        true,
        GameSettings.IsActive[1],
        GameSettings.IsActive[2]
    };

        // 購入順を決定
        int[] allOrder = moneyManager.GetAbilityPurchaseOrder(activePlayers);

        int count = 0;
        for (int i = 0; i < activePlayers.Length; i++)
        {
            if (activePlayers[i])
                count++;
        }

        purchaseOrder = new int[count];
        System.Array.Copy(allOrder, purchaseOrder, count);
        purchaseIndex = 0;

        // 最初のプレイヤーに切り替え
        OpenPurchasePlayer();
    }

    // 現在の購入プレイヤーを開く
    void OpenPurchasePlayer()
    {
        if (purchaseOrder == null || purchaseIndex >= purchaseOrder.Length)
        {
            FinishPurchasePhase();
            return;
        }

        int player = purchaseOrder[purchaseIndex];

        if (purchaseTurnText != null)
        {
            purchaseTurnText.text = "P" + player + " 能力購入ターン";
        }

        // 今回購入するプレイヤーを設定
        moneyManager.SetShopPlayer(player);

        // ショップUIを更新
        if (abilityShopUI != null)
        {
            abilityShopUI.moneyManager = moneyManager;
            abilityShopUI.UpdateAbilityButtons();
            abilityShopUI.UpdateShopImages();
        }

        // 購入するプレイヤーのカーソルを表示
        if (bjDraw != null && bjDraw.cursorManager != null)
        {
            bjDraw.cursorManager.SetTurnCursor(player);
        }

        storePanel.SetActive(true);

        if (gameUI != null)
            gameUI.SetActive(false);

        Debug.Log("P" + player + " の能力購入ターン！");
    }

    // 購入終了ボタン用
    public void NextPurchasePlayer()
    {
        purchaseIndex++;

        if (purchaseIndex >= purchaseOrder.Length)
        {
            FinishPurchasePhase();
            return;
        }

        OpenPurchasePlayer();
    }

    // 全員の購入終了
    void FinishPurchasePhase()
    {
        Debug.Log("全員の能力購入が終了！");

        CloseStore();

        if (bjDraw != null)
        {
            bjDraw.StartGame();
        }

        // 通常のターン表示を戻す
        if (turnManager != null)
        {
            turnManager.ShowTurnText();
        }
    }
}