using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSelectManager : MonoBehaviour
{
    // メモリーバースト
    public void SelectMemoryBurst()
    {
        Debug.Log("MemoryBurstを選択しました");
        SceneManager.LoadScene("PlayerSelect");
    }

    // ブラックジャック
    public void SelectBlackjack()
    {
        Debug.Log("Blackjackを選択しました");
        SceneManager.LoadScene("BJPlayerSelect");
    }

    public void HLGameSelect()
    {
        Debug.Log("HLGameSelectを選択しました");
        SceneManager.LoadScene("HLGameSelect");
    }

    public void HighAndLow()
    {
        Debug.Log("HighAndLowを選択しました");
        SceneManager.LoadScene("High&Low");
    }
    public void HighAndLowSolo()
    {
        Debug.Log("HighAndLowSoloを選択しました");
        SceneManager.LoadScene("High&Lowsolo");
    }

    public void HLGameExplanation()
    {
        Debug.Log("GameExplanationwを選択しました");
        GameExplanationManager.SelectedGameIndex = 1;
        GameExplanationManager.IsHighLowMode = true;
        SceneManager.LoadScene("GameExplanation");
    }

    // 人数選択に戻る
    public void BackToPlayerSelect()
    {
        SceneManager.LoadScene("GameSelect");
    }
}