using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class BJTurnManager : MonoBehaviour
{
    // 現在のターン

    public int currentTurn = 1;


    // プレイヤーごとのボタン

    public Button[] player1Buttons;
    public Button[] player2Buttons;
    public Button[] player3Buttons;


    // 通常ターン表示

    public TMP_Text turnText;

    // 能力購入中は通常ターン表示を隠す
    private bool hideTurnText = false;


    // 行動順

    private List<int> turnOrder = new List<int>();


    // 開始

    void Start()
    {
        UpdateButtonState();
    }


    // 所持金が多い順に行動順を設定

    public void SetTurnOrder(int[] money, bool[] activePlayers)
    {
        turnOrder.Clear();

        for (int i = 0; i < 3; i++)
        {
            if (activePlayers[i])
                turnOrder.Add(i + 1);
        }

        turnOrder = turnOrder
            .OrderByDescending(player => money[player - 1])
            .ThenBy(player => player)
            .ToList();


        if (turnOrder.Count > 0)
            currentTurn = turnOrder[0];


        UpdateButtonState();

        Debug.Log(
            "行動順：" +
            string.Join(" → ", turnOrder)
        );
    }


    // ターンを最初に戻す

    public void ResetTurn()
    {
        currentTurn =
            turnOrder.Count > 0
                ? turnOrder[0]
                : 1;

        UpdateButtonState();
    }


    // 次のターンへ

    public int NextTurn(
        bool[] activePlayers,
        bool[] finishedPlayers)
    {
        int currentIndex =
            turnOrder.IndexOf(currentTurn);


        for (
            int i = currentIndex + 1;
            i < turnOrder.Count;
            i++
        )
        {
            int player = turnOrder[i];
            int index = player - 1;


            if (
                activePlayers[index] &&
                !finishedPlayers[index]
            )
            {
                currentTurn = player;

                UpdateButtonState();

                return currentTurn;
            }
        }


        // 全員終了
        UpdateButtonState();

        return 4;
    }


    // 現在のターン取得

    public int GetCurrentTurn()
    {
        return currentTurn;
    }


    // ボタン状態更新

    void UpdateButtonState()
    {
        SetButtonsInteractable(
            player1Buttons,
            currentTurn == 1
        );

        SetButtonsInteractable(
            player2Buttons,
            currentTurn == 2
        );

        SetButtonsInteractable(
            player3Buttons,
            currentTurn == 3
        );


        // ターン表示も更新
        UpdateTurnText();
    }


    // ターン表示更新

    void UpdateTurnText()
    {
        if (turnText == null)
            return;


        // 能力購入中は通常ターン表示を出さない
        if (hideTurnText)
        {
            turnText.text = "";
            return;
        }


        if (currentTurn == 1)
        {
            turnText.text = "P1のターン";
        }
        else if (currentTurn == 2)
        {
            turnText.text = "P2のターン";
        }
        else if (currentTurn == 3)
        {
            turnText.text = "P3のターン";
        }
        else
        {
            turnText.text = "";
        }
    }


    // 能力購入中
    // 通常ターン表示を消す

    public void HideTurnText()
    {
        hideTurnText = true;

        if (turnText != null)
        {
            turnText.text = "";
        }
    }


    // 通常ターン表示に戻す

    public void ShowTurnText()
    {
        hideTurnText = false;

        UpdateTurnText();
    }


    // ボタンの有効 / 無効

    void SetButtonsInteractable(
        Button[] buttons,
        bool interactable)
    {
        if (buttons == null)
            return;


        foreach (Button button in buttons)
        {
            if (button != null)
                button.interactable = interactable;
        }
    }
}