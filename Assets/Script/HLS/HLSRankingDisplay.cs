
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine;

public class HLSRankingDisplay : MonoBehaviour
{
    [Header("ランキング表示")]
    [SerializeField] private TextMeshProUGUI firstPlaceText;
    [SerializeField] private TextMeshProUGUI secondPlaceText;
    [SerializeField] private TextMeshProUGUI thirdPlaceText;

    private void Start()
    {
        UpdateRanking();
    }

    public void UpdateRanking()
    {
        List<int> ranking = HLSRankingManager.GetRanking();

        firstPlaceText.text = ranking.Count >= 1
            ? $"1st  {ranking[0]} pt"
            : "1st  ---";

        secondPlaceText.text = ranking.Count >= 2
            ? $"2nd  {ranking[1]} pt"
            : "2nd  ---";

        thirdPlaceText.text = ranking.Count >= 3
            ? $"3rd  {ranking[2]} pt"
            : "3rd  ---";
    }
}
