using UnityEngine;
using UnityEngine.UI;

public class AbilityShopUI : MonoBehaviour
{
    [Header("管理")]
    public MoneyManager moneyManager;

    [Header("新しい能力ボタン")]
    public Button[] abilityButtons = new Button[6];

    [Header("かけ金UP")]
    public Image betUpImage;
    public Sprite betUpNormalSprite;
    public Sprite betUpGraySprite;

    [Header("勝ち金UP")]
    public Image winUpImage;
    public Sprite winUpNormalSprite;
    public Sprite winUpGraySprite;


    void Start()
    {
        UpdateShopImages();

        for (int i = 0; i < abilityButtons.Length; i++)
        {
            int index = i;

            if (abilityButtons[i] != null)
            {
                abilityButtons[i].onClick.AddListener(
                    () => BuyAbility(index)
                );
            }
        }

        UpdateAbilityButtons();
    }

    public void UpdateShopImages()
    {
        if (moneyManager == null)
            return;


        // かけ金UP
        // 最大Lv.10

        if (betUpImage != null)
        {
            if (GetCurrentBetLevel() >= 10)
            {
                betUpImage.sprite = betUpGraySprite;
            }
            else
            {
                betUpImage.sprite = betUpNormalSprite;
            }
        }


        // 勝ち金UP
        // 最大Lv.3

        if (winUpImage != null)
        {
            if (GetCurrentWinLevel() >= 3)
            {
                winUpImage.sprite = winUpGraySprite;
            }
            else
            {
                winUpImage.sprite = winUpNormalSprite;
            }
        }
    }

    int GetCurrentBetLevel()
    {
        int player = moneyManager.currentShopPlayer;

        if (player == 1)
            return moneyManager.betUpStage1;

        if (player == 2)
            return moneyManager.betUpStage2;

        if (player == 3)
            return moneyManager.betUpStage3;

        return 0;
    }

    int GetCurrentWinLevel()
    {
        int player = moneyManager.currentShopPlayer;

        if (player == 1)
            return moneyManager.winStage1;

        if (player == 2)
            return moneyManager.winStage2;

        if (player == 3)
            return moneyManager.winStage3;

        return 0;
    }

    public void UpdateAbilityButtons()
    {
        if (moneyManager == null) return;

        for (int i = 0; i < abilityButtons.Length; i++)
        {
            if (abilityButtons[i] == null) continue;

            abilityButtons[i].interactable =
                !moneyManager.purchasedAbilities[i];
        }
    }

    public void BuyAbility(int abilityIndex)
    {

        Debug.Log("能力ボタンが押されました：" + abilityIndex);

        if (moneyManager == null) return;

        int player = moneyManager.currentShopPlayer;

        if (moneyManager.PurchaseNewAbility(player, abilityIndex))
        {
            Debug.Log("P" + player + " が能力 " + abilityIndex + " を購入！");
            UpdateAbilityButtons();
        }
        else
        {
            Debug.Log("ポイント不足、または購入できない能力です！");
        }
    }
}