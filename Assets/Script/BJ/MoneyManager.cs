using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    private static MoneyManager instance;
    public static MoneyManager Instance => instance;
    public BJAbilityManager abilityManager;
    public AbilityShopUI abilityShopUI;
    // 所持金

    public int money1 = 1000;
    public int money2 = 1000;
    public int money3 = 1000;

    // ポイント
    public int point1 = 30;
    public int point2 = 30;
    public int point3 = 30;

    // 能力の購入済みフラグ（全プレイヤー共通）
    public bool[] purchasedAbilities = new bool[6];

    // 能力の購入価格
    public int[] abilityPrices = { 30, 40, 60, 40, 60, 70 };
    
    // ベット額
    public int bet1 = 0;
    public int bet2 = 0;
    public int bet3 = 0;

    // 現在ショップを開いているプレイヤー
    public int currentShopPlayer = 1;

    // 表示用

    public TMP_Text moneyText1;
    public TMP_Text moneyText2;
    public TMP_Text moneyText3;

    // ポイント表示
    public TMP_Text pointText1;
    public TMP_Text pointText2;
    public TMP_Text pointText3;

    // 勝ち金UPの段階
    public int winStage1 = 0;
    public int winStage2 = 0;
    public int winStage3 = 0;


    public int betUpStage1 = 0;
    public int betUpStage2 = 0;
    public int betUpStage3 = 0;

    public BJdraw bjDraw;
    public TMP_Text dealerInfoText;

    private bool refunded1 = false;
    private bool refunded2 = false;
    private bool refunded3 = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    // ベットする
    public void PlaceBet(int player)
    {
        if (player == 1)
        {
            money1 -= bet1;
            Debug.Log("P1 ベット後の所持金：" + money1);
        }
        else if (player == 2)
        {
            money2 -= bet2;
            Debug.Log("P2 ベット後の所持金：" + money2);
        }
        else if (player == 3)
        {
            money3 -= bet3;
            Debug.Log("P3 ベット後の所持金：" + money3);
        }

        UpdateUI();
    }

    // ダブルダウンの追加BET
    public void DoubleDown(int player)
    {
        if (player == 1)
        {
            money1 -= bet1;
            bet1 *= 2;
        }
        else if (player == 2)
        {
            money2 -= bet2;
            bet2 *= 2;
        }
        else if (player == 3)
        {
            money3 -= bet3;
            bet3 *= 2;
        }

        Debug.Log("P" + player + " ダブルダウン！");
        UpdateUI();
    }

    // 勝ち
    public void Win(int player)
    {
        int bet = 0;
        int stage = 0;

        if (player == 1)
        {
            bet = bet1;
            stage = winStage1;
        }
        else if (player == 2)
        {
            bet = bet2;
            stage = winStage2;
        }
        else if (player == 3)
        {
            bet = bet3;
            stage = winStage3;
        }

        float[] multipliers = { 1.0f, 1.2f, 1.5f, 2.0f };

        int reward = bet + Mathf.RoundToInt(bet * multipliers[stage]);

        // 能力0：自分以外の勝ち金を半分にする
        if (abilityManager != null)
        {
            int abilityUser = abilityManager.GetAbilityUser(0);

            if (abilityUser != 0 && abilityUser != player)
            {
                reward = bet + (reward - bet) / 2;
                Debug.Log("P" + abilityUser + "の能力でP" + player + "の報酬が半分になった！");
            }
        }

        if (player == 1) money1 += reward;
        else if (player == 2) money2 += reward;
        else if (player == 3) money3 += reward;

        Debug.Log("P" + player + " 勝ち！報酬：" + reward);
        UpdateUI();
    }


    // 負け
    public void Lose(int player)
    {
        // BETした時点でお金を引いているので、
        // 負けた場合は何もしない

        Debug.Log("P" + player + " 負け！");

        UpdateUI();
    }

    // バースト無効による掛け金返却
    public void RefundBet(int player)
    {
        if (player == 1)
        {
            if (refunded1) return;
            refunded1 = true;
            money1 += bet1;
        }
        else if (player == 2)
        {
            if (refunded2) return;
            refunded2 = true;
            money2 += bet2;
        }
        else if (player == 3)
        {
            if (refunded3) return;
            refunded3 = true;
            money3 += bet3;
        }
        else
        {
            return;
        }

        Debug.Log("P" + player + " バースト無効！掛け金返却");

        UpdateUI();
    }

    public void ResetRefundFlags()
    {
        refunded1 = false;
        refunded2 = false;
        refunded3 = false;
    }

    // 引き分け
    public void Draw(int player)
    {
        if (player == 1)
        {
            money1 += bet1;
        }
        else if (player == 2)
        {
            money2 += bet2;
        }
        else if (player == 3)
        {
            money3 += bet3;
        }

        Debug.Log("P" + player + " 引き分け！");

        UpdateUI();
    }

    public int GetBetLimit(int player)
    {
        if (player == 1)
            return 500 + betUpStage1 * 50;

        else if (player == 2)
            return 500 + betUpStage2 * 50;

        else if (player == 3)
            return 500 + betUpStage3 * 50;

        return 500;
    }
    // P1 BET +10

    public void IncreaseBet1()
    {
        bet1 += 10;

        int limit = GetBetLimit(1);

        if (bet1 > limit)
            bet1 = limit;

        UpdateUI();
    }

    // P2 BET +10
    public void IncreaseBet2()
    {
        bet2 += 10;

        int limit = GetBetLimit(2);

        if (bet2 > limit)
            bet2 = limit;

        UpdateUI();
    }

    // P3 BET +10
    public void IncreaseBet3()
    {
        bet3 += 10;

        int limit = GetBetLimit(3);

        if (bet3 > limit)
            bet3 = limit;

        UpdateUI();
    }

    // P1 BET -10
    public void DecreaseBet1()
    {
        bet1 -= 10;

        if (bet1 < 10)
            bet1 = 10;

        UpdateUI();
    }

    // P2 BET -10
    public void DecreaseBet2()
    {
        bet2 -= 10;

        if (bet2 < 10)
            bet2 = 10;

        UpdateUI();
    }

    // P3 BET -10
    public void DecreaseBet3()
    {
        bet3 -= 10;

        if (bet3 < 10)
            bet3 = 10;

        UpdateUI();
    }

    public void ChangeBet(int player, int amount)
    {
        int limit = GetBetLimit(player);

        if (player == 1)
            bet1 = Mathf.Clamp(bet1 + amount, 0, limit);
        else if (player == 2)
            bet2 = Mathf.Clamp(bet2 + amount, 0, limit);
        else if (player == 3)
            bet3 = Mathf.Clamp(bet3 + amount, 0, limit);

        UpdateUI();
    }

    // UI更新
    void UpdateUI()
    {
        if (moneyText1 != null)
            moneyText1.text = "Money: " + money1 + "\nBET: " + bet1;

        if (moneyText2 != null)
            moneyText2.text = "Money: " + money2 + "\nBET: " + bet2;

        if (moneyText3 != null)
            moneyText3.text = "Money: " + money3 + "\nBET: " + bet3;

        if (pointText1 != null)
            pointText1.text = "POINT: " + point1;

        if (pointText2 != null)
            pointText2.text = "POINT: " + point2;

        if (pointText3 != null)
            pointText3.text = "POINT: " + point3;
    }

    public void BuyWinUp()
    {
        int price = 250;
        int player = currentShopPlayer;

        if (player == 1)
        {
            if (winStage1 >= 3 || money1 < price) return;

            money1 -= price;
            winStage1++;
        }
        else if (player == 2)
        {
            if (winStage2 >= 3 || money2 < price) return;

            money2 -= price;
            winStage2++;
        }
        else if (player == 3)
        {
            if (winStage3 >= 3 || money3 < price) return;

            money3 -= price;
            winStage3++;
        }

        Debug.Log("P" + player + " 勝ち金UP！現在の段階：" +
            (player == 1 ? winStage1 : player == 2 ? winStage2 : winStage3));

        abilityManager?.SyncMoneyAbilities(this);

        if (abilityShopUI != null)
            abilityShopUI.UpdateShopImages();

        UpdateUI();
    }

    public void SetShopPlayer(int player)
    {
        currentShopPlayer = player;
        Debug.Log("P" + player + " のショップを開きました");
    }

    // 能力購入の順番を決める
    public int[] GetAbilityPurchaseOrder(bool[] activePlayers)
    {
        int[] order = new int[3];
        int count = 0;

        for (int i = 0; i < 3; i++)
        {
            if (activePlayers[i])
                order[count++] = i + 1;
        }

        System.Array.Sort(order, 0, count,
            System.Collections.Generic.Comparer<int>.Create((a, b) =>
            {
                int moneyA = a == 1 ? money1 : a == 2 ? money2 : money3;
                int moneyB = b == 1 ? money1 : b == 2 ? money2 : money3;

                if (moneyA != moneyB)
                    return moneyA.CompareTo(moneyB);

                int pointA = a == 1 ? point1 : a == 2 ? point2 : point3;
                int pointB = b == 1 ? point1 : b == 2 ? point2 : point3;

                if (pointA != pointB)
                    return pointA.CompareTo(pointB);

                return a.CompareTo(b);
            }));

        return order;
    }

    // ポイントを消費する
    public bool TrySpendPoints(int player, int price)
    {
        if (player == 1)
        {
            if (point1 < price) return false;
            point1 -= price;
        }
        else if (player == 2)
        {
            if (point2 < price) return false;
            point2 -= price;
        }
        else if (player == 3)
        {
            if (point3 < price) return false;
            point3 -= price;
        }
        else
        {
            return false;
        }

        UpdateUI();
        return true;
    }

    // 能力を購入する共通処理
    public bool TryPurchaseAbility(int player, int abilityIndex, int price)
    {
        // 番号が正しいか確認
        if (abilityIndex < 0 || abilityIndex >= purchasedAbilities.Length)
            return false;

        // 誰かが購入済みなら買えない
        if (purchasedAbilities[abilityIndex])
            return false;

        // ポイントを消費
        if (!TrySpendPoints(player, price))
            return false;

        // 購入済みにする
        purchasedAbilities[abilityIndex] = true;

        Debug.Log("P" + player + " が能力 " + abilityIndex + " を購入！");
        return true;
    }

    public bool PurchaseNewAbility(int player, int abilityIndex)
    {
        if (abilityIndex < 0 || abilityIndex >= abilityPrices.Length)
            return false;

        if (!TryPurchaseAbility(player, abilityIndex, abilityPrices[abilityIndex]))
            return false;

        Debug.Log("購入判定成功！ P" + player + " 能力：" + abilityIndex);

        if (abilityManager != null)
        {

            abilityManager.UseNewAbility(abilityIndex, player);

            if (abilityIndex == 4)
            {
                abilityManager.AddNoDrawOthers(player - 1);
                abilityManager.UseNoDrawOthers(player - 1);
            }

            // 能力⑥：自分のバースト無効
            if (abilityIndex == 5)
            {
                abilityManager.AddBustGuard(player - 1);
                abilityManager.ActivateBustGuard(player - 1);
            }

            // 能力④：他のプレイヤーのカードを1枚隠す
            if (abilityIndex == 3)
            {
                Debug.Log("P" + player + " が能力④を購入しました！");
            }

            // 能力②：自分以外にカードを1枚追加
            if (abilityIndex == 1)
            {
                if (bjDraw == null)
                {
                    Debug.LogError("BJdrawが設定されていません！");
                }
                else
                {
                    bjDraw.AddOneCardToOthers(player);
                }
            }
        }

        UpdateUI();

        return true;
    }

    public void BuyBetUp()
    {
        Debug.Log("BuyBetUpが呼ばれました！");

        int price = 100;
        int player = currentShopPlayer;

        if (player == 1)
        {
            if (betUpStage1 >= 10 || money1 < price) return;

            money1 -= price;
            betUpStage1++;
        }
        else if (player == 2)
        {
            if (betUpStage2 >= 10 || money2 < price) return;

            money2 -= price;
            betUpStage2++;
        }
        else if (player == 3)
        {
            if (betUpStage3 >= 10 || money3 < price) return;

            money3 -= price;
            betUpStage3++;
        }
        else
        {
            return;
        }

        Debug.Log("P" + player + " 掛け金UP！");

        abilityManager?.SyncMoneyAbilities(this);

        // ★購入直後に画像を更新
        if (abilityShopUI != null)
            abilityShopUI.UpdateShopImages();

        UpdateUI();
    }

    // バースト無効を購入
    // バースト無効を購入・即時発動
    public void BuyBustGuard()
    {
        int price = 250;
        int player = currentShopPlayer;

        if (player < 1 || player > 3)
            return;

        if (abilityManager == null)
            return;

        if (player == 1 && money1 < price) return;
        if (player == 2 && money2 < price) return;
        if (player == 3 && money3 < price) return;

        if (player == 1) money1 -= price;
        if (player == 2) money2 -= price;
        if (player == 3) money3 -= price;

        abilityManager.AddBustGuard(player - 1);
        abilityManager.ActivateBustGuard(player - 1);

        Debug.Log("P" + player + " バースト無効を購入・発動！");
        UpdateUI();
    }

    // 引き直しを購入
    public void BuyRedraw()
    {
        int price = 100;
        int player = currentShopPlayer;

        if (player == 1)
        {
            if (hasRedrawAlready(0) || money1 < price)
                return;

            money1 -= price;
        }
        else if (player == 2)
        {
            if (hasRedrawAlready(1) || money2 < price)
                return;

            money2 -= price;
        }
        else if (player == 3)
        {
            if (hasRedrawAlready(2) || money3 < price)
                return;

            money3 -= price;
        }
        else
        {
            return;
        }

        abilityManager.AddRedraw(player - 1);

        Debug.Log("P" + player + " 引き直しを購入！");
        UpdateUI();
    }

    // 強制1枚追加を購入
    public void BuyForceRedraw()
    {
        int price = 700;
        int player = currentShopPlayer;

        if (player == 1)
        {
            if (hasForceRedrawAlready(0) || money1 < price)
                return;

            money1 -= price;
        }
        else if (player == 2)
        {
            if (hasForceRedrawAlready(1) || money2 < price)
                return;

            money2 -= price;
        }
        else if (player == 3)
        {
            if (hasForceRedrawAlready(2) || money3 < price)
                return;

            money3 -= price;
        }
        else
        {
            return;
        }

        abilityManager.AddForceRedraw(player - 1);

        Debug.Log("P" + player + " 強制1枚追加を購入！");
        UpdateUI();
    }

    public void BuyNoDrawOthers()
    {
        int price = 300;
        int player = currentShopPlayer;

        if (player < 1 || player > 3)
            return;

        if (abilityManager == null)
            return;

        int index = player - 1;

        /// すでに誰かが発動していたら購入できない
        if (abilityManager.noDrawOthersUser != 0)
            return;

        // すでに購入済みなら終了
        if (abilityManager.hasNoDrawOthers[index])
            return;

        // 所持金チェック
        if (player == 1 && money1 < price) return;
        if (player == 2 && money2 < price) return;
        if (player == 3 && money3 < price) return;

        // 代金を支払う
        if (player == 1) money1 -= price;
        if (player == 2) money2 -= price;
        if (player == 3) money3 -= price;

        // 能力を購入
        abilityManager.AddNoDrawOthers(index);

        // 購入と同時に発動
        abilityManager.UseNoDrawOthers(index);

        Debug.Log("購入直後の発動者：" + abilityManager.noDrawOthersUser);

        Debug.Log("P" + player + " 自分以外ドロー禁止を発動！");

        UpdateUI();
    }

    // ディーラー情報を購入
    public void BuyDealerInfo()
    {
        int price = 50;
        int player = currentShopPlayer;

        

        // 誰かがすでに購入していたら購入できない
        if (abilityManager.hasDealerInfo[0] ||
            abilityManager.hasDealerInfo[1] ||
            abilityManager.hasDealerInfo[2])
        {
            Debug.Log("今ラウンドの17サーチは購入済みです！");
            return;
        }

        if (player == 1)
        {
            if (money1 < price) return;
            money1 -= price;
        }
        else if (player == 2)
        {
            if (money2 < price) return;
            money2 -= price;
        }
        else if (player == 3)
        {
            if (money3 < price) return;
            money3 -= price;
        }
        else
        {
            return;
        }

        abilityManager.AddDealerInfo(player - 1);

        Debug.Log("P" + player + " 17サーチを購入！");

        UpdateUI();

        // 購入したプレイヤーのターンに応じて判定
        if (bjDraw != null)
        {
            bjDraw.CheckDealerInfoCurrentPlayer();
        }
    }

    private bool hasRedrawAlready(int playerIndex)
    {
        return abilityManager.hasRedraw[playerIndex];
    }

    private bool hasForceRedrawAlready(int playerIndex)
    {
        return abilityManager.hasForceRedraw[playerIndex];
    }

    private bool hasDealerInfoAlready(int playerIndex)
    {
        return abilityManager.hasDealerInfo[playerIndex];
    }

    public void ResetBet()
    {
        bet1 = 0;
        bet2 = 0;
        bet3 = 0;

        UpdateUI();

        Debug.Log("全プレイヤーのBETをリセットしました");
    }

    public void ResetPurchasedAbilities()
    {
        for (int i = 0; i < purchasedAbilities.Length; i++)
        {
            purchasedAbilities[i] = false;
        }

        Debug.Log("購入済みフラグをリセットしました");

        for (int i = 0; i < purchasedAbilities.Length; i++)
        {
            Debug.Log("能力" + i + "：" + purchasedAbilities[i]);
        }

        if (abilityShopUI != null)
        {
            abilityShopUI.UpdateAbilityButtons();
        }
    }
}