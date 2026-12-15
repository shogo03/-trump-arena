
using System.Collections.Generic;
using UnityEngine;

public class MemoryBurstDeck : MonoBehaviour
{
    [Header("スペードのカード画像")]
    [SerializeField] private Sprite[] spadeCards;

    [Header("ハートのカード画像")]
    [SerializeField] private Sprite[] heartCards;

    [Header("ダイヤのカード画像")]
    [SerializeField] private Sprite[] diamondCards;

    [Header("クラブのカード画像")]
    [SerializeField] private Sprite[] clubCards;

    private readonly List<Card> availableCards = new();
    private readonly List<Card> cards = new();

    public int TotalCardCount => cards.Count;

    public bool Initialize(int requestedCardCount)
    {
        availableCards.Clear();
        cards.Clear();

        if (requestedCardCount < 2 || requestedCardCount % 2 != 0)
        {
            Debug.LogError("カード枚数は2以上の偶数にしてください。");
            return false;
        }

        if (!AddCards(spadeCards, Suit.Spade) ||
            !AddCards(heartCards, Suit.Heart) ||
            !AddCards(diamondCards, Suit.Diamond) ||
            !AddCards(clubCards, Suit.Club))
        {
            availableCards.Clear();
            return false;
        }

        // 同じ数字のカードが2枚以上必要
        Dictionary<int, int> numberCounts = new();

        foreach (Card card in availableCards)
        {
            if (!numberCounts.ContainsKey(card.number))
                numberCounts[card.number] = 0;

            numberCounts[card.number]++;
        }

        List<int> pairNumbers = new();

        foreach (var item in numberCounts)
        {
            if (item.Value >= 2)
                pairNumbers.Add(item.Key);
        }

        int requiredPairs = requestedCardCount / 2;

        if (pairNumbers.Count < requiredPairs)
        {
            Debug.LogError(
                $"ペア数が足りません。必要：{requiredPairs}ペア / 作成可能：{pairNumbers.Count}ペア"
            );
            return false;
        }

        // ペアにする数字をシャッフル
        Shuffle(pairNumbers);

        // 選んだ数字から異なるマークのカードを2枚ずつ選択
        for (int i = 0; i < requiredPairs; i++)
        {
            int number = pairNumbers[i];

            List<Card> candidates = availableCards.FindAll(
                card => card.number == number
            );

            Shuffle(candidates);

            cards.Add(candidates[0]);
            cards.Add(candidates[1]);
        }

        // 完成したカードをシャッフル
        Shuffle(cards);

        Debug.Log(
            $"デッキ作成完了：{cards.Count}枚（{requiredPairs}ペア）"
        );

        return true;
    }

    private bool AddCards(Sprite[] images, Suit suit)
    {
        if (images == null)
            return true;

        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == null)
            {
                Debug.LogError($"{suit} の Element {i} が未設定です。");
                return false;
            }

            int number = i + 1;

            availableCards.Add(
                new Card(suit, number, images[i])
            );
        }

        return true;
    }

    private void Shuffle<T>(List<T> target)
    {
        for (int i = target.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            (target[i], target[randomIndex]) =
                (target[randomIndex], target[i]);
        }
    }

    public Card DrawCard()
    {
        if (cards.Count == 0)
        {
            Debug.LogError("山札が空です。");
            return null;
        }

        Card card = cards[0];
        cards.RemoveAt(0);

        return card;
    }
}
