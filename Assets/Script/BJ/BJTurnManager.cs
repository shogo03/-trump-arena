
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class BJTurnManager : MonoBehaviour
{
    public int currentTurn = 1;

    public Button[] player1Buttons;
    public Button[] player2Buttons;
    public Button[] player3Buttons;

    // 行動順（プレイヤー番号）
    private List<int> turnOrder = new List<int>();

    void Start()
    {
        UpdateButtonState();
    }

    // 所持金が多い順にターンを設定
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

        Debug.Log("行動順：" + string.Join(" → ", turnOrder));
    }

    public void ResetTurn()
    {
        currentTurn = turnOrder.Count > 0 ? turnOrder[0] : 1;
        UpdateButtonState();
    }

    public int NextTurn(bool[] activePlayers, bool[] finishedPlayers)
    {
        int currentIndex = turnOrder.IndexOf(currentTurn);

        for (int i = currentIndex + 1; i < turnOrder.Count; i++)
        {
            int player = turnOrder[i];
            int index = player - 1;

            if (activePlayers[index] && !finishedPlayers[index])
            {
                currentTurn = player;
                UpdateButtonState();
                return currentTurn;
            }
        }

        UpdateButtonState();
        return 4;
    }

    public int GetCurrentTurn()
    {
        return currentTurn;
    }

    void UpdateButtonState()
    {
        SetButtonsInteractable(player1Buttons, currentTurn == 1);
        SetButtonsInteractable(player2Buttons, currentTurn == 2);
        SetButtonsInteractable(player3Buttons, currentTurn == 3);
    }

    void SetButtonsInteractable(Button[] buttons, bool interactable)
    {
        if (buttons == null) return;

        foreach (Button button in buttons)
        {
            if (button != null)
                button.interactable = interactable;
        }
    }
}
