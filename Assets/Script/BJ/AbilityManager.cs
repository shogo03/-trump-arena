using UnityEngine;

public class BJAbilityManager : MonoBehaviour
{

    // 新しい6種類の能力を使ったプレイヤー
    // 0 = 未使用、1 = P1、2 = P2、3 = P3
    public int[] abilityUser = new int[6];

    // プレイヤーごとの能力強化段階

    public int[] winMoneyLevel = new int[3];
    public int[] betLimitLevel = new int[3];


    // バースト無効の所持数

    public int[] bustGuardCount = new int[3];
    public bool[] bustGuardActive = new bool[3];

    // その他の能力

    // 引き直し
    public bool[] hasRedraw = new bool[3];

    // 自分以外に強制1枚
    public bool[] hasForceRedraw = new bool[3];

    // ディーラーが17以上か分かる
    public bool[] hasDealerInfo = new bool[3];

    // 自分以外ドローなし
    public bool[] hasNoDrawOthers = new bool[3];

    // 自分以外ドロー禁止を発動したプレイヤー（0＝未発動）
    public int noDrawOthersUser = 0;

    // 能力を使用する
    public bool UseNewAbility(int abilityIndex, int player)
    {
        if (abilityIndex < 0 || abilityIndex >= abilityUser.Length)
            return false;

        // すでに誰かが使っていたら使用できない
        if (abilityUser[abilityIndex] != 0)
            return false;

        abilityUser[abilityIndex] = player;

        Debug.Log("P" + player + " が能力 " + abilityIndex + " を使用！");
        return true;
    }

    // 能力を使ったプレイヤーを取得する
    public int GetAbilityUser(int abilityIndex)
    {
        if (abilityIndex < 0 || abilityIndex >= abilityUser.Length)
            return 0;

        return abilityUser[abilityIndex];
    }

    // 新しいラウンド開始時にリセット
    public void ResetNewAbilities()
    {
        for (int i = 0; i < abilityUser.Length; i++)
        {
            abilityUser[i] = 0;
        }

        // 自分以外ドロー禁止をリセット
        noDrawOthersUser = 0;

        for (int i = 0; i < 3; i++)
        {
            hasNoDrawOthers[i] = false;
        }
    }

    // MoneyManagerとの同期
    public void SyncMoneyAbilities(MoneyManager money)
    {
        winMoneyLevel[0] = money.winStage1;
        winMoneyLevel[1] = money.winStage2;
        winMoneyLevel[2] = money.winStage3;

        betLimitLevel[0] = money.betUpStage1;
        betLimitLevel[1] = money.betUpStage2;
        betLimitLevel[2] = money.betUpStage3;
    }


    // バースト無効を購入

    public void AddBustGuard(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return;

        bustGuardCount[playerIndex]++;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " バースト無効の残り回数：" +
            bustGuardCount[playerIndex]
        );
    }


    // バースト無効を使用
    public bool UseBustGuard(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return false;

        if (bustGuardCount[playerIndex] <= 0)
            return false;

        bustGuardCount[playerIndex]--;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " バースト無効を使用！"
        );

        return true;
    }

    public void ActivateBustGuard(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return;

        if (bustGuardCount[playerIndex] <= 0)
        {
            Debug.Log("バースト無効を持っていません！");
            return;
        }

        if (bustGuardActive[playerIndex])
        {
            Debug.Log("すでに発動中です！");
            return;
        }

        bustGuardActive[playerIndex] = true;

        // 発動した瞬間に回数を消費
        bustGuardCount[playerIndex]--;

        Debug.Log("P" + (playerIndex + 1) +
            " バースト無効を発動！残り回数：" + bustGuardCount[playerIndex]);
    }

    public bool IsBustGuardActive(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3) return false;

        if (!bustGuardActive[playerIndex]) return false;

        // 発動状態だけ解除する（回数は減らさない）
        bustGuardActive[playerIndex] = false;

        Debug.Log("P" + (playerIndex + 1) + " バースト無効が発動しました！");
        return true;
    }

    // 引き直しを購入
    public void AddRedraw(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return;

        hasRedraw[playerIndex] = true;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " 引き直しを購入！"
        );
    }

    // 強制1枚追加を購入
    public void AddForceRedraw(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return;

        hasForceRedraw[playerIndex] = true;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " 強制1枚追加を購入！"
        );
    }


    // ディーラー情報を購入
    public void AddDealerInfo(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return;

        hasDealerInfo[playerIndex] = true;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " ディーラー17以上情報を購入！"
        );
    }


    // 引き直しを使用
    public bool UseRedraw(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return false;

        if (!hasRedraw[playerIndex])
            return false;

        hasRedraw[playerIndex] = false;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " 引き直しを使用！"
        );

        return true;
    }


    // 強制1枚追加を使用
    public bool UseForceRedraw(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return false;

        if (!hasForceRedraw[playerIndex])
            return false;

        hasForceRedraw[playerIndex] = false;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " 強制1枚追加を使用！"
        );

        return true;
    }


    // ディーラー情報を使用
    public bool UseDealerInfo(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return false;

        if (!hasDealerInfo[playerIndex])
            return false;

        // 今回は使用しても消費しない
        Debug.Log(
            "P" + (playerIndex + 1) +
            " ディーラー情報を使用！"
        );

        return true;
    }

    public void AddNoDrawOthers(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return;

        hasNoDrawOthers[playerIndex] = true;

        Debug.Log(
            "P" + (playerIndex + 1) +
            " 自分以外ドローなしを購入！"
        );
    }

    public bool UseNoDrawOthers(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= 3)
            return false;

        if (!hasNoDrawOthers[playerIndex])
            return false;

        hasNoDrawOthers[playerIndex] = false;

        // 使用したプレイヤーを記録（1～3）
        noDrawOthersUser = playerIndex + 1;

        Debug.Log("P" + (playerIndex + 1) + " が自分以外ドロー禁止を発動！");
        Debug.Log("UseNoDrawOthersが呼ばれた！ 発動者：" + noDrawOthersUser);
        return true;
        
    }

    public void ResetBustGuardActive()
    {
        for (int i = 0; i < 3; i++)
        {
            bustGuardActive[i] = false;
        }

        Debug.Log("バースト無効の発動状態をリセットしました！");
    }
}