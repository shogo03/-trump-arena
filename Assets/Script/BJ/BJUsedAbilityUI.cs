using UnityEngine;

public class BJUsedAbilityUI : MonoBehaviour
{
    [Header("能力管理")]
    public BJAbilityManager abilityManager;

    [Header("使用中の能力アイコン")]
    // 0 = 勝ち金半分
    // 1 = カード1枚追加
    // 2 = 17以上まで引かせる
    // 3 = カード1枚を隠す
    // 4 = 自分以外ドローなし
    // 5 = バースト無効
    public GameObject[] abilityIcons = new GameObject[6];


    void Start()
    {
        HideAll();
        UpdateUsedAbilities();
    }


    // 使用された能力だけ表示
    public void UpdateUsedAbilities()
    {
        if (abilityManager == null)
            return;

        for (int i = 0; i < abilityIcons.Length; i++)
        {
            if (abilityIcons[i] == null)
                continue;

            // abilityUser
            // 0 = 未使用
            // 1～3 = 誰かが使用済み
            bool used =
                i < abilityManager.abilityUser.Length &&
                abilityManager.abilityUser[i] != 0;

            abilityIcons[i].SetActive(used);
        }
    }


    // 全部非表示
    public void HideAll()
    {
        if (abilityIcons == null)
            return;

        foreach (GameObject icon in abilityIcons)
        {
            if (icon != null)
                icon.SetActive(false);
        }
    }
}
