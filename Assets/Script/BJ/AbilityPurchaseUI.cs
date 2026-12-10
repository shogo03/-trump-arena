using UnityEngine;
using UnityEngine.UI;

public class AbilityPurchaseUI : MonoBehaviour
{
    [Header("管理")]
    public MoneyManager moneyManager;

    [Header("能力ボタン6個")]
    public Button[] abilityButtons = new Button[6];

    void Start()
    {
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

        UpdateButtons();
    }

    // 能力を購入する
    public void BuyAbility(int abilityIndex)
    {
        if (moneyManager == null)
        {
            Debug.LogError("MoneyManagerが設定されていません！");
            return;
        }

        int player = moneyManager.currentShopPlayer;

        if (moneyManager.PurchaseNewAbility(player, abilityIndex))
        {
            //Debug.Log("P" + player + "が能力" + abilityIndex + "を購入！");
            UpdateButtons();
        }
        else
        {
            Debug.Log("ポイント不足、または購入できません！");
        }
    }

    // 購入済みボタンを押せなくする
    public void UpdateButtons()
    {
        if (moneyManager == null) return;

        for (int i = 0; i < abilityButtons.Length; i++)
        {
            if (abilityButtons[i] == null) continue;

            abilityButtons[i].interactable =
                !moneyManager.purchasedAbilities[i];
        }
    }
}
