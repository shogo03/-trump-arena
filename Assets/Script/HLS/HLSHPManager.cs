
using UnityEngine;
using UnityEngine.UI;

public class HLSHPManager : MonoBehaviour
{
    [Header("HP設定")]
    [SerializeField] private int maxHP = 3;
    private int currentHP;

    [Header("ハート画像")]
    [SerializeField] private Image[] heartImages;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    public int CurrentHP => currentHP;

    private void Start()
    {
        Initialize();
    }

    // HP初期化
    public void Initialize()
    {
        currentHP = maxHP;
        UpdateHPUI();
    }

    // ダメージ処理
    public bool TakeDamage()
    {
        if (currentHP <= 0)
            return false;

        currentHP--;

        UpdateHPUI();

        Debug.Log("HP：" + currentHP);

        return currentHP <= 0;
    }

    // ハート表示更新
    private void UpdateHPUI()
    {
        if (heartImages == null)
            return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null)
                continue;

            heartImages[i].sprite =
                i < currentHP ? fullHeart : emptyHeart;
        }
    }
}
