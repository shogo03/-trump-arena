using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BJdraw : MonoBehaviour
{
    public Deck deck;
    public GameObject cardPrefab;
    public Transform handArea;
    public Transform handArea2;
    public Transform handArea3;
    public Text pointText;
    public Text pointText2;
    public Text pointText3;

    public Text resultText;
    public Text resultText2;
    public Text resultText3;

    public MoneyManager moneyManager;


    public BJDealer bjDealer;
    public BJResult bjResult;

    public TMP_Text dealerInfoText;

    public Vector2 cardSize = new Vector2(60, 80);

    public Text roundText;
    public Text gameEndText;

    // 最初のカード配布中かどうか
    private bool isInitialDeal = true;

    private bool isBust = false;
    private bool isBust2 = false;
    private bool isBust3 = false;

    bool resultsShown = false;

    private bool betConfirmed1 = false;
    private bool betConfirmed2 = false;
    private bool betConfirmed3 = false;

    // ダブルダウンを使用したか
    private bool doubleDown1 = false;
    private bool doubleDown2 = false;
    private bool doubleDown3 = false;

    private bool isStand = false;
    private bool isStand2 = false;
    private bool isStand3 = false;

    // P1の引き直し管理
    private bool hasHit1 = false;
    private bool hasRedrawn1 = false;

    // P2の引き直し管理
    private bool hasHit2 = false;
    private bool hasRedrawn2 = false;

    private bool hasHit3 = false;
    private bool hasRedrawn3 = false;

    // バースト無効で返金されたか
    private bool bustGuardUsed1 = false;
    private bool bustGuardUsed2 = false;
    private bool bustGuardUsed3 = false;


    private bool forceCardHidden1 = false;
    private bool forceCardHidden2 = false;
    private bool forceCardHidden3 = false;

    private bool hiddenAbilityUsed1 = false;
    private bool hiddenAbilityUsed2 = false;
    private bool hiddenAbilityUsed3 = false;

    private int hiddenCardIndex1 = -1;
    private int hiddenCardIndex2 = -1;
    private int hiddenCardIndex3 = -1;

    // 隠されたカードをめくったか
    private bool hiddenRevealed1 = false;
    private bool hiddenRevealed2 = false;
    private bool hiddenRevealed3 = false;

    // ディーラー公開後、プレイヤーがめくるのを待っているか
    private bool waitingForHiddenReveal = false;

    // ディーラーの最終点数
    private int finalDealerTotal = 0;

    public BJCardManager cardManager;
    public BJTurnManager turnManager;
    public BJRoundManager roundManager;
    public BJAbilityManager abilityManager;
    public BJCursorManager cursorManager;

    // カード公開ボタン
    public GameObject revealButton1;
    public GameObject revealButton2;
    public GameObject revealButton3;

    // カード公開の順番
    private int revealInputPlayer = 1;

    public StoreUI storeUI;

    [Header("プレイヤーUI")]
    public GameObject player2UI;
    public GameObject player3UI;

    public BJUsedAbilityUI usedAbilityUI;

    public void DrawCard()
    {
        

        if (!isInitialDeal && turnManager.GetCurrentTurn() != 1)
        {
            Debug.Log("現在はP1のターンではありません");
            return;
        }

        // 自分以外ドロー禁止の能力チェック
        if (!isInitialDeal && abilityManager != null)
        {
            int user = abilityManager.noDrawOthersUser;

            if (user != 0 && user != 1)
            {
                Debug.Log("能力によってP1はカードを引けません！");
                return;
            }
        }

        if (isBust)
        {
            Debug.Log("P1はバーストしているため引けません");
            return;
        }

        if (isStand)
        {
            Debug.Log("STAND中はカードを引けません");
            return;
        }

        if (!isInitialDeal && !betConfirmed1)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        

        if (deck == null)
        {
            Debug.LogError("Deckが未設定！");
            return;
        }

        if (cardPrefab == null)
        {
            Debug.LogError("Card Prefabが未設定！");
            return;
        }

        if (handArea == null)
        {
            Debug.LogError("Hand Areaが未設定！");
            return;
        }

        if (cardManager == null)
        {
            Debug.LogError("BJCardManagerが設定されていません！");
            return;
        }

        if (!isInitialDeal)
        {
            hasHit1 = true;
        }

        cardManager.DrawAndDisplayCard(deck, cardManager.hand, handArea, cardPrefab, cardSize, isInitialDeal);

        UpdatePoint();
    }

    public void DrawCard2()
    {

        if (!isInitialDeal && turnManager.GetCurrentTurn() != 2)
        {
            Debug.Log("現在はP2のターンではありません");
            return;
        }

        // 自分以外ドロー禁止の能力チェック
        if (!isInitialDeal && abilityManager != null)
        {
            int user = abilityManager.noDrawOthersUser;

            Debug.Log("ドロー禁止の発動者：" + user);

            if (user != 0 && user != 2)
            {
                Debug.Log("能力によってP2はカードを引けません！");
                return;
            }
        }

        if (isBust2)
        {
            Debug.Log("P2はバーストしているため引けません");
            return;
        }

        if (isStand2)
        {
            Debug.Log("2人目はSTAND中です");
            return;
        }

        if (!isInitialDeal && !betConfirmed2)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        if (cardManager == null)
        {
            Debug.LogError("BJCardManagerが設定されていません！");
            return;
        }

        if (!isInitialDeal)
        {
            hasHit2 = true;
        }

        cardManager.DrawAndDisplayCard(deck, cardManager.hand2, handArea2, cardPrefab, cardSize, isInitialDeal);



        //cardManager.RevealCards(cardManager.hand2, handArea2);


        UpdatePoint2();
    }

    public void DrawCard3()
    {

        if (!isInitialDeal && turnManager.GetCurrentTurn() != 3)
        {
            Debug.Log("現在はP3のターンではありません");
            return;
        }

        // 自分以外ドロー禁止の能力チェック
        if (!isInitialDeal && abilityManager != null)
        {
            int user = abilityManager.noDrawOthersUser;

            if (user != 0 && user != 3)
            {
                Debug.Log("能力によってP3はカードを引けません！");
                return;
            }
        }

        if (isBust3)
        {
            Debug.Log("P3はバーストしているため引けません");
            return;
        }

        if (isStand3)
        {
            Debug.Log("3人目はSTAND中です");
            return;
        }

        if (!isInitialDeal && !betConfirmed3)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        if (cardManager == null)
        {
            Debug.LogError("BJCardManagerが設定されていません！");
            return;
        }

        if (!isInitialDeal)
        {
            hasHit3 = true;
        }

        cardManager.DrawAndDisplayCard(deck, cardManager.hand3, handArea3, cardPrefab, cardSize, isInitialDeal);
        //Debug.Log("P3 HIT後の手札枚数：" + cardManager.hand3.Count);
        UpdatePoint3();
    }

    public void ConfirmBet1()
    {
        if (turnManager.GetCurrentTurn() != 1 || betConfirmed1)
            return;

        moneyManager.PlaceBet(1);
        betConfirmed1 = true;

        cardManager.RevealCards(cardManager.hand, handArea);
        ApplyHiddenCardAbility(abilityManager.GetAbilityUser(3));
        RehideAbilityCard(1);
        UpdatePoint();
        CheckAutoDrawAbility(1);
        Debug.Log("プレイヤー1のBET確定！");
    }

    public void ConfirmBet2()
    {
        if (turnManager.GetCurrentTurn() != 2 || betConfirmed2)
            return;

        moneyManager.PlaceBet(2);
        betConfirmed2 = true;

        cardManager.RevealCards(cardManager.hand2, handArea2);
        ApplyHiddenCardAbility(abilityManager.GetAbilityUser(3));
        RehideAbilityCard(2);
        UpdatePoint2();
        CheckAutoDrawAbility(2);
        Debug.Log("プレイヤー2のBET確定！");
    }

    public void ConfirmBet3()
    {
        if (turnManager.GetCurrentTurn() != 3 || betConfirmed3)
            return;

        moneyManager.PlaceBet(3);
        betConfirmed3 = true;

        cardManager.RevealCards(cardManager.hand3, handArea3);
        ApplyHiddenCardAbility(abilityManager.GetAbilityUser(3));
        RehideAbilityCard(3);
        UpdatePoint3();
        CheckAutoDrawAbility(3);
        Debug.Log("プレイヤー3のBET確定！");
    }

    public void DoubleDown1()
    {
        if (turnManager.GetCurrentTurn() != 1 || !betConfirmed1 || doubleDown1)
            return;

        if (cardManager.hand.Count != 2)
            return;

        moneyManager.DoubleDown(1);
        doubleDown1 = true;

        DrawCard();

        if (!isBust)
        {
            isStand = true;
            Debug.Log("P1：ダブルダウン！");
            NextTurn();
        }
    }

    public void DoubleDown2()
    {
        if (turnManager.GetCurrentTurn() != 2 || !betConfirmed2 || doubleDown2)
            return;

        // 最初の2枚だけで使用可能
        if (cardManager.hand2.Count != 2)
            return;

        moneyManager.DoubleDown(2);

        doubleDown2 = true;

        // カードを1枚だけ引く
        DrawCard2();

        // バーストしていなければ強制STAND
        if (!isBust2)
        {
            isStand2 = true;
            Debug.Log("P2：ダブルダウン！");
            NextTurn();
        }
    }

    public void DoubleDown3()
    {
        if (turnManager.GetCurrentTurn() != 3 || !betConfirmed3 || doubleDown3)
            return;

        // 最初の2枚だけで使用可能
        if (cardManager.hand3.Count != 2)
            return;

        moneyManager.DoubleDown(3);

        doubleDown3 = true;

        // カードを1枚だけ引く
        DrawCard3();

        // バーストしていなければ強制STAND
        if (!isBust3)
        {
            isStand3 = true;
            Debug.Log("P3：ダブルダウン！");
            NextTurn();
        }
    }

    void UpdatePoint(bool advanceTurn = true)
    {
        if (isInitialDeal) return;

        cardManager.UpdatePointText(cardManager.hand, pointText, handArea, deck.cardBackImage);
        CheckBust(cardManager.hand, pointText, advanceTurn);
    }

    void UpdatePoint2(bool advanceTurn = true)
    {
        if (isInitialDeal) return;

        cardManager.UpdatePointText(cardManager.hand2,pointText2,handArea2,deck.cardBackImage);
        CheckBust(cardManager.hand2, pointText2, advanceTurn);
    }

    void UpdatePoint3(bool advanceTurn = true)
    {
        if (isInitialDeal) return;

        cardManager.UpdatePointText(cardManager.hand3,pointText3,handArea3,deck.cardBackImage);
        CheckBust(cardManager.hand3, pointText3, advanceTurn);
    }

    void CheckBust(List<Card> playerHand, Text targetText, bool advanceTurn = true)
    {

        Debug.Log("CheckBustが呼ばれた！");

        if (isInitialDeal) return;

        // 隠されたカードを除外した合計を計算
        int hiddenIndex = -1;

        if (playerHand == cardManager.hand && !hiddenRevealed1)
            hiddenIndex = hiddenCardIndex1;
        else if (playerHand == cardManager.hand2 && !hiddenRevealed2)
            hiddenIndex = hiddenCardIndex2;
        else if (playerHand == cardManager.hand3 && !hiddenRevealed3)
            hiddenIndex = hiddenCardIndex3;

        // 裏向きのカードを除いた手札を作る
        List<Card> visibleHand = new List<Card>(playerHand);

        if (hiddenIndex >= 0 && hiddenIndex < visibleHand.Count)
        {
            visibleHand.RemoveAt(hiddenIndex);
        }

        // 表向きのカードだけで合計を計算
        int total = cardManager.CalculatePoint(visibleHand);
        Debug.Log("バースト判定の合計：" + total);


        // 21以下ならバーストしない
        if (total <= 21)
            return;

        if (playerHand == cardManager.hand && (isBust || bustGuardUsed1)) return;
        if (playerHand == cardManager.hand2 && (isBust2 || bustGuardUsed2)) return;
        if (playerHand == cardManager.hand3 && (isBust3 || bustGuardUsed3)) return;

        targetText.text = "バースト！ 合計：" + total;

        // P1
        if (playerHand == cardManager.hand)
        {
            if (isBust) return;

            

            // バースト無効を持っている場合
            if (abilityManager != null && abilityManager.IsBustGuardActive(0))
            {
                bustGuardUsed1 = true;
                moneyManager.RefundBet(1);
                isStand = true;

                targetText.text = "バースト無効！掛け金返却！";
                Debug.Log("P1返金処理を実行！ BET額：" + moneyManager.bet1);
                if (advanceTurn)
                {
                    NextTurn();
                }
                return;
            }

            isBust = true;
            isStand = true;
            Debug.Log("P1バースト状態：" + isBust);
        }
        // P2
        else if (playerHand == cardManager.hand2)
        {
            if (isBust2) return;

            if (abilityManager != null && abilityManager.IsBustGuardActive(1))
            {
                bustGuardUsed2 = true;
                moneyManager.RefundBet(2);
                isStand2 = true;

                targetText.text = "バースト無効！掛け金返却！";
                Debug.Log("P2返金処理を実行！ BET額：" + moneyManager.bet2);
                if (advanceTurn)
                {
                    NextTurn();
                }
                return;
            }

            isBust2 = true;
            isStand2 = true;
            Debug.Log("P2バースト状態：" + isBust2);
        }
        // P3
        else if (playerHand == cardManager.hand3)
        {
            if (isBust3) return;

            if (abilityManager != null && abilityManager.IsBustGuardActive(2))
            {
                bustGuardUsed3 = true;
                moneyManager.RefundBet(3);
                isStand3 = true;

                targetText.text = "バースト無効！掛け金返却！";
                Debug.Log("P3返金処理を実行！ BET額：" + moneyManager.bet3);
                if (advanceTurn)
                {
                    NextTurn();
                }
                return;
            }

            isBust3 = true;
            isStand3 = true;
            Debug.Log("P3バースト状態：" + isBust3);
        }

        if (advanceTurn)
        {
            NextTurn();
        }
    }

    public void Stand()
    {
        if (!isInitialDeal && !betConfirmed1)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        if (turnManager.GetCurrentTurn() != 1) return;
        if (isStand || isBust) return;
        int buyer = abilityManager.GetAbilityUser(2);

        // 17まで引く能力を使われた相手だけ、17未満ではSTANDできない
        if (buyer != 0 && buyer != 1 &&
            cardManager.CalculatePoint(cardManager.hand) < 17)
        {
            Debug.Log("17未満なのでSTANDできません！");
            return;
        }

        isStand = true;
        Debug.Log("P1：STAND！");
        NextTurn();
    }

    public void Stand2()
    {

        if (!isInitialDeal && !betConfirmed2)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        if (turnManager.GetCurrentTurn() != 2) return;
        if (isStand2 || isBust2) return;
        int buyer = abilityManager.GetAbilityUser(2);

        // 17まで引く能力を使われた相手だけ制限
        if (buyer != 0 && buyer != 2 &&
            cardManager.CalculatePoint(cardManager.hand2) < 17)
        {
            Debug.Log("17未満なのでSTANDできません！");
            return;
        }

        isStand2 = true;
        Debug.Log("P2：STAND！");
        NextTurn();
    }

    public void Stand3()
    {

        if (!isInitialDeal && !betConfirmed3)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        if (turnManager.GetCurrentTurn() != 3) return;
        if (isStand3 || isBust3) return;
        int buyer = abilityManager.GetAbilityUser(2);

        // 17まで引く能力を使われた相手だけ制限
        if (buyer != 0 && buyer != 3 &&
            cardManager.CalculatePoint(cardManager.hand3) < 17)
        {
            Debug.Log("17未満なのでSTANDできません！");
            return;
        }

        isStand3 = true;
        Debug.Log("P3：STAND！");
        NextTurn();
    }
    public void StartGame()
    {

        UpdateRoundText();

        // 所持金が多い順にターンを決定
        bool[] activePlayers =
        {
            true,
            GameSettings.IsActive[1],
            GameSettings.IsActive[2]
        };

        int[] playerMoney =
        {
            moneyManager.money1,
            moneyManager.money2,
            moneyManager.money3
        };

        turnManager.SetTurnOrder(playerMoney, activePlayers);

        // 最初のプレイヤーのカーソルを表示
        if (cursorManager != null)
        {
            cursorManager.SetTurnCursor(turnManager.GetCurrentTurn());
        }

        isInitialDeal = true;

        // BET確定状態をリセット
        betConfirmed1 = false;
        betConfirmed2 = false;
        betConfirmed3 = false;

        // P1に2枚（常に参加）
        DrawCard();
        DrawCard();

        // P2が参加している場合
        if (GameSettings.IsActive[1])
        {
            DrawCard2();
            DrawCard2();
        }

        // P3が参加している場合
        if (GameSettings.IsActive[2])
        {
            DrawCard3();
            DrawCard3();
        }

        // ディーラーに2枚
        bjDealer.DrawDealerCard();
        bjDealer.DrawDealerCard();

        isInitialDeal = false;

        Debug.Log("カードを配りました。BETを確定してください！");

        // ダブルダウン使用状態をリセット
        doubleDown1 = false;
        doubleDown2 = false;
        doubleDown3 = false;
    }

    void Start()
    {
        UpdatePlayerUI();

        // ラウンド開始時にストアを開く
        storeUI.StartPurchasePhase();
    }

    void Update()
    {
        if (!waitingForHiddenReveal) return;

        if (Gamepad.current == null) return;

        // Bボタンが押されたとき
        if (!Gamepad.current.buttonEast.wasPressedThisFrame) return;

        // 次に公開するプレイヤーを探す
        while (revealInputPlayer <= 3)
        {
            int player = revealInputPlayer;
            revealInputPlayer++;

            if (player == 1 && !hiddenRevealed1)
            {
                if (!isBust)
                    RevealHiddenCard1();
                else
                    hiddenRevealed1 = true;

                continue;
            }

            if (player == 2 && !hiddenRevealed2)
            {
                if (!isBust2)
                    RevealHiddenCard2();
                else
                    hiddenRevealed2 = true;

                continue;
            }

            if (player == 3 && !hiddenRevealed3)
            {
                if (!isBust3)
                    RevealHiddenCard3();
                else
                    hiddenRevealed3 = true;

                continue;
            }
        }

        // 全員の公開が終わったら結果を表示
        if (hiddenRevealed1 && hiddenRevealed2 && hiddenRevealed3)
        {
            ShowWinnerResults();
        }
    }

    void CheckAllStand()
    {
        if (isStand && isStand2 && isStand3)
        {
            DealerTurn();
        }
    }

    void DealerTurn()
    {
        if (bjDealer == null || bjResult == null)
        {
            Debug.LogError("BJDealerまたはBJResultが設定されていません！");
            return;
        }

        // すでにカード公開待ちなら二重実行しない
        if (waitingForHiddenReveal) return;

        // ディーラーのターン
        finalDealerTotal = bjDealer.DealerTurn();
        revealInputPlayer = 1;

        // 隠されたカードがあるプレイヤーだけ公開待ちにする
        // バースト済みのプレイヤーも公開をスキップする
        hiddenRevealed1 = hiddenCardIndex1 < 0 || !GameSettings.IsActive[0] || isBust;
        hiddenRevealed2 = hiddenCardIndex2 < 0 || !GameSettings.IsActive[1] || isBust2;
        hiddenRevealed3 = hiddenCardIndex3 < 0 || !GameSettings.IsActive[2] || isBust3;

        // 1人でも公開待ちがいるか確認
        if (!hiddenRevealed1 || !hiddenRevealed2 || !hiddenRevealed3)
        {
            waitingForHiddenReveal = true;
            Debug.Log("隠されたカードを各プレイヤーがめくってください！");
            return;
        }

        // 隠されたカードがなければ、そのまま勝敗判定
        ShowWinnerResults();
    }

    void ShowWinnerResults()
    {

        if (resultsShown) return;
        resultsShown = true;

        AddRankingPoints();

        // P1の勝敗判定
        bjResult.CheckWinner(cardManager.hand, resultText, "P1", finalDealerTotal, isBust, moneyManager, bustGuardUsed1);

        // P2の勝敗判定
        if (GameSettings.IsActive[1])
        {
            bjResult.CheckWinner(cardManager.hand2, resultText2, "P2", finalDealerTotal, isBust2, moneyManager, bustGuardUsed2);
        }

        // P3の勝敗判定
        if (GameSettings.IsActive[2])
        {
            bjResult.CheckWinner(cardManager.hand3, resultText3, "P3", finalDealerTotal, isBust3, moneyManager, bustGuardUsed3);
        }

        waitingForHiddenReveal = false;
        StartCoroutine(WaitNextRound());
    }

    void AddRankingPoints()
    {
        int[] scores =
        {
        cardManager.CalculatePoint(cardManager.hand),
        cardManager.CalculatePoint(cardManager.hand2),
        cardManager.CalculatePoint(cardManager.hand3)
        };

        bool[] active =
        {
        true,
        GameSettings.IsActive[1],
        GameSettings.IsActive[2]
        };

        bool[] bust =
        {
        isBust,
        isBust2,
        isBust3
        };

        int[] rewards = { 30, 20, 10 };

        for (int i = 0; i < 3; i++)
        {
            if (!active[i]) continue;

            int rank = 1;

            for (int j = 0; j < 3; j++)
            {
                if (i == j || !active[j]) continue;

                // バーストしていないプレイヤーが上位
                if (bust[i] && !bust[j])
                {
                    rank++;
                }
                // バーストしていない場合は点数で比較
                else if (bust[i] == bust[j] &&
                         !bust[i] &&
                         scores[j] > scores[i])
                {
                    rank++;
                }
            }

            int reward = rewards[rank - 1];

            if (i == 0) moneyManager.point1 += reward;
            if (i == 1) moneyManager.point2 += reward;
            if (i == 2) moneyManager.point3 += reward;
        }
    }

    // 各プレイヤー用の公開ボタン
    public void RevealHiddenCard1()
    {
        RevealHiddenCard(1);
    }

    public void RevealHiddenCard2()
    {
        RevealHiddenCard(2);
    }

    public void RevealHiddenCard3()
    {
        RevealHiddenCard(3);
    }

    // 指定したプレイヤーのカードをめくる
    void RevealHiddenCard(int player)
    {
        if (!waitingForHiddenReveal) return;

        // バースト済みのプレイヤーは公開しない
        if (player == 1 && isBust) return;
        if (player == 2 && isBust2) return;
        if (player == 3 && isBust3) return;

        List<Card> hand = null;
        Transform area = null;
        int index = -1;

        if (player == 1)
        {
            if (hiddenRevealed1) return;

            hand = cardManager.hand;
            area = handArea;
            index = hiddenCardIndex1;
            hiddenRevealed1 = true;
        }
        else if (player == 2)
        {
            if (hiddenRevealed2) return;

            hand = cardManager.hand2;
            area = handArea2;
            index = hiddenCardIndex2;
            hiddenRevealed2 = true;
        }
        else if (player == 3)
        {
            if (hiddenRevealed3) return;

            hand = cardManager.hand3;
            area = handArea3;
            index = hiddenCardIndex3;
            hiddenRevealed3 = true;
        }

        // 隠されたカードを表向きにする
        if (hand != null && index >= 0 && index < hand.Count)
        {
            Image cardImage = area.GetChild(index).GetComponent<Image>();

            if (cardImage != null)
            {
                cardImage.sprite = hand[index].image;
            }
        }

        // 公開したプレイヤーのポイントを更新
        if (player == 1) UpdatePoint(false);
        if (player == 2) UpdatePoint2(false);
        if (player == 3) UpdatePoint3(false);

        Debug.Log("P" + player + "がカードを公開しました！");

        // 隠されたカードを持つ全員が公開したか確認
        if (hiddenRevealed1 && hiddenRevealed2 && hiddenRevealed3)
        {
            ShowWinnerResults();
        }
    }

    void NextTurn()
    {
        bool[] activePlayers =
        {
        GameSettings.IsActive[0],
        GameSettings.IsActive[1],
        GameSettings.IsActive[2]
        };

        bool[] finishedPlayers =
        {
        isStand || isBust,
        isStand2 || isBust2,
        isStand3 || isBust3
        };

        // 次のプレイヤーを取得
        int nextTurn = turnManager.NextTurn(
            activePlayers,
            finishedPlayers
        );

        // 全員終了
        if (nextTurn == 4)
        {
            // 全員のカーソルを非表示
            if (cursorManager != null)
            {
                cursorManager.SetTurnCursor(0);
            }

            

            Debug.Log("全員終了！ディーラーのターン！");
            DealerTurn();
            return;
        }

        // 次のプレイヤーのカーソルだけ表示
        if (cursorManager != null)
        {
            cursorManager.SetTurnCursor(nextTurn);
        }

        // 強制追加されたカードを本人のターン開始時に表向きにする
        if (nextTurn == 1 && forceCardHidden1 && betConfirmed1)
        {
            cardManager.RevealCards(cardManager.hand, handArea);
            RehideAbilityCard(1);
            forceCardHidden1 = false;
        }
        else if (nextTurn == 2 && forceCardHidden2 && betConfirmed2)
        {
            cardManager.RevealCards(cardManager.hand2, handArea2);
            RehideAbilityCard(2);
            forceCardHidden2 = false;
        }
        else if (nextTurn == 3 && forceCardHidden3 && betConfirmed3)
        {
            cardManager.RevealCards(cardManager.hand3, handArea3);
            RehideAbilityCard(3);
            forceCardHidden3 = false;
        }

        Debug.Log("プレイヤー" + nextTurn + "のターン！");
    }

    void UpdateRoundText()
    {
        if (roundText != null)
        {
            roundText.text = roundManager.GetRoundText();
        }
    }

    IEnumerator WaitNextRound()
    {
        // 結果を3秒間表示
        yield return new WaitForSeconds(3f);

        NextRound();
    }

    void NextRound()
    {
        if (roundManager.IsLastRound())
        {
            Debug.Log("全10ラウンド終了！");

            // リザルトSceneへ移動
            SceneManager.LoadScene("BJResult");

            return;
        }

        // 次のラウンドへ
        roundManager.NextRound();

        // 返金済みフラグをリセット
        moneyManager.ResetRefundFlags();

        StartNextRound();
    }

    void StartNextRound()
    {
        Debug.Log(roundManager.currentRound + "ラウンド目開始！");

        // 全プレイヤーのBETを0にする
        moneyManager.ResetBet();

        resultsShown = false;

        // 手札をリセット
        cardManager.hand.Clear();
        cardManager.hand2.Clear();
        cardManager.hand3.Clear();

        // 画面上のカードを削除
        cardManager.ClearCards(handArea);
        cardManager.ClearCards(handArea2);
        cardManager.ClearCards(handArea3);

        forceCardHidden1 = false;
        forceCardHidden2 = false;
        forceCardHidden3 = false;

        hiddenAbilityUsed1 = false;
        hiddenAbilityUsed2 = false;
        hiddenAbilityUsed3 = false;

        hiddenCardIndex1 = -1;
        hiddenCardIndex2 = -1;
        hiddenCardIndex3 = -1;

        // カード公開状態をリセット
        hiddenRevealed1 = false;
        hiddenRevealed2 = false;
        hiddenRevealed3 = false;

        waitingForHiddenReveal = false;
        finalDealerTotal = 0;

        // 次のラウンドはP1から公開順を開始
        revealInputPlayer = 1;

        // ディーラーの手札をリセット
        bjDealer.ResetDealer();

        // 点数と結果をリセット
        if (pointText != null) pointText.text = "合計：0";
        if (pointText2 != null) pointText2.text = "合計：0";
        if (pointText3 != null) pointText3.text = "合計：0";

        if (resultText != null) resultText.text = "";
        if (resultText2 != null) resultText2.text = "";
        if (resultText3 != null) resultText3.text = "";

        // プレイヤーの状態をリセット
        isBust = false;
        isBust2 = false;
        isBust3 = false;

        isStand = false;
        isStand2 = false;
        isStand3 = false;

        bustGuardUsed1 = false;
        bustGuardUsed2 = false;
        bustGuardUsed3 = false;

        if (abilityManager != null)
        {
            abilityManager.ResetBustGuardActive();
            abilityManager.ResetNewAbilities();
        }

        // 購入済みフラグをリセット
        moneyManager.ResetPurchasedAbilities();

        // 引き直し能力の使用状態をリセット
        hasHit1 = false;
        hasHit2 = false;
        hasHit3 = false;

        hasRedrawn1 = false;
        hasRedrawn2 = false;
        hasRedrawn3 = false;

        // P1のディーラー情報能力をリセット
        abilityManager.hasDealerInfo[0] = false;
        abilityManager.hasDealerInfo[1] = false;
        abilityManager.hasDealerInfo[2] = false;

        turnManager.ResetTurn();

        UpdateRoundText();

        // カーソルを再表示
        if (cursorManager != null)
        {
            //cursorManager.UpdateCursors();
            cursorManager.SetTurnCursor(1);
        }

        // 次のラウンド開始
        storeUI.StartPurchasePhase();
    }

    void ShowFinalResult()
    {
        int p1 = moneyManager.money1;
        int p2 = moneyManager.money2;
        int p3 = moneyManager.money3;

        // 最高所持金を調べる
        int maxMoney = p1;

        if (GameSettings.IsActive[1] && p2 > maxMoney)
            maxMoney = p2;

        if (GameSettings.IsActive[2] && p3 > maxMoney)
            maxMoney = p3;

        string result = "最終結果\n";

        // 1位のプレイヤーを表示
        if (p1 == maxMoney)
            result += "P1 1位！\n";

        if (GameSettings.IsActive[1] && p2 == maxMoney)
            result += "P2 1位！\n";

        if (GameSettings.IsActive[2] && p3 == maxMoney)
            result += "P3 1位！\n";

        // 参加しているプレイヤーだけ所持金を表示
        result += "\nP1：" + p1 + " チップ";

        if (GameSettings.IsActive[1])
            result += "\nP2：" + p2 + " チップ";

        if (GameSettings.IsActive[2])
            result += "\nP3：" + p3 + " チップ";

        if (gameEndText != null)
            gameEndText.text = result;

        Debug.Log(result);
    }

    public int GetCurrentTurn()
    {
        return turnManager.GetCurrentTurn();
    }

    void UpdatePlayerUI()
    {
        if (player2UI != null)
            player2UI.SetActive(GameSettings.IsActive[1]);

        if (player3UI != null)
            player3UI.SetActive(GameSettings.IsActive[2]);
    }

    public void ChangeBetCurrentPlayer(int amount)
    {
        int player = turnManager.GetCurrentTurn();

        if (player == 1)
        {
            if (betConfirmed1) return;
        }
        else if (player == 2)
        {
            if (betConfirmed2) return;
        }
        else if (player == 3)
        {
            if (betConfirmed3) return;
        }
        else
        {
            return;
        }

        moneyManager.ChangeBet(player, amount);
    }

    // BET変更
    public void IncreaseBet1()
    {
        if (turnManager.GetCurrentTurn() != 1)
            return;

        if (betConfirmed1)
            return;

        moneyManager.IncreaseBet1();
    }

    public void DecreaseBet1()
    {
        if (turnManager.GetCurrentTurn() != 1)
            return;

        if (betConfirmed1)
            return;

        moneyManager.DecreaseBet1();
    }

    public void IncreaseBet2()
    {
        if (turnManager.GetCurrentTurn() != 2)
            return;

        if (betConfirmed2)
            return;

        moneyManager.IncreaseBet2();
    }

    public void DecreaseBet2()
    {
        if (turnManager.GetCurrentTurn() != 2)
            return;

        if (betConfirmed2)
            return;

        moneyManager.DecreaseBet2();
    }

    public void IncreaseBet3()
    {
        if (turnManager.GetCurrentTurn() != 3)
            return;

        if (betConfirmed3)
            return;

        moneyManager.IncreaseBet3();
    }

    public void DecreaseBet3()
    {
        if (turnManager.GetCurrentTurn() != 3)
            return;

        if (betConfirmed3)
            return;

        moneyManager.DecreaseBet3();
    }

    public void Redraw1()
    {
        // P1のターンか確認
        if (turnManager.GetCurrentTurn() != 1)
            return;

        // BET確定前なら使えない
        if (!betConfirmed1)
            return;

        // HIT後・使用済みなら使えない
        if (hasHit1 || hasRedrawn1)
            return;

        // 引き直し能力を持っているか確認
        if (abilityManager == null ||
            !abilityManager.UseRedraw(0))
        {
            Debug.Log("引き直し能力を持っていません！");
            return;
        }

        // 古い手札を消す
        cardManager.hand.Clear();
        cardManager.ClearCards(handArea);

        // 状態をリセット
        isBust = false;
        isStand = false;
        hasRedrawn1 = true;

        // 新しいカードを2枚配る
        cardManager.DrawAndDisplayCard(
            deck, cardManager.hand, handArea,
            cardPrefab, cardSize, false
        );

        cardManager.DrawAndDisplayCard(
            deck, cardManager.hand, handArea,
            cardPrefab, cardSize, false
        );

        // 点数更新
        UpdatePoint();

        Debug.Log("P1 引き直し完了！");
    }

    public void Redraw2()
    {
        // P2のターンか確認
        if (turnManager.GetCurrentTurn() != 2)
            return;

        // BET確定前なら使えない
        if (!betConfirmed2)
            return;

        // HIT後・使用済みなら使えない
        if (hasHit2 || hasRedrawn2)
            return;

        // 引き直し能力を持っているか確認
        if (abilityManager == null ||
            !abilityManager.UseRedraw(1))
        {
            Debug.Log("P2は引き直し能力を持っていません！");
            return;
        }

        // 古い手札を消す
        cardManager.hand2.Clear();
        cardManager.ClearCards(handArea2);

        // 状態をリセット
        isBust2 = false;
        isStand2 = false;
        hasRedrawn2 = true;

        // 新しいカードを2枚配る
        cardManager.DrawAndDisplayCard(
            deck, cardManager.hand2, handArea2,
            cardPrefab, cardSize, false
        );

        cardManager.DrawAndDisplayCard(
            deck, cardManager.hand2, handArea2,
            cardPrefab, cardSize, false
        );

        // 点数更新
        UpdatePoint2();

        Debug.Log("P2 引き直し完了！");
    }

    public void Redraw3()
    {
        // P3のターンか確認
        if (turnManager.GetCurrentTurn() != 3)
            return;

        // BET確定前なら使えない
        if (!betConfirmed3)
            return;

        // HIT後・使用済みなら使えない
        if (hasHit3 || hasRedrawn3)
            return;

        // 引き直し能力を持っているか確認
        if (abilityManager == null ||
            !abilityManager.UseRedraw(2))
        {
            Debug.Log("P3は引き直し能力を持っていません！");
            return;
        }

        // 古い手札を消す
        cardManager.hand3.Clear();
        cardManager.ClearCards(handArea3);

        // 状態をリセット
        isBust3 = false;
        isStand3 = false;
        hasRedrawn3 = true;

        // 新しいカードを2枚配る
        cardManager.DrawAndDisplayCard(
            deck, cardManager.hand3, handArea3,
            cardPrefab, cardSize, false
        );

        cardManager.DrawAndDisplayCard(
            deck, cardManager.hand3, handArea3,
            cardPrefab, cardSize, false
        );

        // 点数更新
        UpdatePoint3();

        Debug.Log("P3 引き直し完了！");
    }

    public void RedrawCurrentPlayer()
    {
        int turn = turnManager.GetCurrentTurn();

        if (turn == 1)
        {
            Redraw1();
        }
        else if (turn == 2)
        {
            Redraw2();
        }
        else if (turn == 3)
        {
            Redraw3();
        }
    }

    public void CheckDealerInfoCurrentPlayer()
    {
        int player = turnManager.GetCurrentTurn();

        if (bjDealer == null)
        {
            Debug.LogError("BJDealerが設定されていません！");
            return;
        }

        int dealerTotal = bjDealer.GetDealerTotal();

        string result;

        if (dealerTotal >= 17)
        {
            result = "ディーラーは17以上です";
        }
        else
        {
            result = "ディーラーは17未満です";
        }

        if (dealerInfoText != null)
        {
            dealerInfoText.text = result;
            dealerInfoText.gameObject.SetActive(true);
        }

        Debug.Log(
            "P" + player +
            " 17サーチ結果：" +
            result +
            "（現在の点数：" +
            dealerTotal +
            "）"
        );
    }

    public void UseDealerInfo()
    {
        int currentPlayer = turnManager.GetCurrentTurn();

        // 17サーチを所持しているか確認
        if (!abilityManager.UseDealerInfo(currentPlayer - 1))
        {
            Debug.Log("17サーチを持っていません！");
            return;
        }

        int dealerTotal = bjDealer.GetDealerTotal();

        if (dealerTotal >= 17)
        {
            dealerInfoText.text = "ディーラーは17以上です";
        }
        else
        {
            dealerInfoText.text = "ディーラーは17未満です";
        }

        dealerInfoText.gameObject.SetActive(true);

        Debug.Log("17サーチ結果：" + dealerTotal);
    }

    public void AddOneCardToOthers(int buyer)
    {
        // P1
        if (buyer != 1 && !isBust)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand, handArea,
                cardPrefab, cardSize, true
            );
            forceCardHidden1 = true;
        }

        // P2
        if (buyer != 2 && GameSettings.IsActive[1] && !isBust2)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand2, handArea2,
                cardPrefab, cardSize, true
            );
            forceCardHidden2 = true;
        }

        // P3
        if (buyer != 3 && GameSettings.IsActive[2] && !isBust3)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand3, handArea3,
                cardPrefab, cardSize, true
            );
            forceCardHidden3 = true;
        }

        Debug.Log("P" + buyer + "の能力で他のプレイヤーにカードを追加しました！");
    }


    public void DrawOthersUntil17(int buyer)
    {
        // P1
        if (buyer != 1 && !isBust)
        {
            while (cardManager.CalculatePoint(cardManager.hand) < 17)
            {
                cardManager.DrawAndDisplayCard(
                    deck, cardManager.hand, handArea,
                    cardPrefab, cardSize, true
                );
            }
        }

        // P2
        if (buyer != 2 && GameSettings.IsActive[1] && !isBust2)
        {
            while (cardManager.CalculatePoint(cardManager.hand2) < 17)
            {
                cardManager.DrawAndDisplayCard(
                    deck, cardManager.hand2, handArea2,
                    cardPrefab, cardSize, true
                );
            }
        }

        // P3
        if (buyer != 3 && GameSettings.IsActive[2] && !isBust3)
        {
            while (cardManager.CalculatePoint(cardManager.hand3) < 17)
            {
                cardManager.DrawAndDisplayCard(
                    deck, cardManager.hand3, handArea3,
                    cardPrefab, cardSize, true
                );
            }
        }

        Debug.Log("自分以外のプレイヤーを17以上にしました！");
    }

    public void ForceRedraw1()
    {
        // P1のターンでなければ使用できない
        if (turnManager.GetCurrentTurn() != 1)
        {
            Debug.Log("P1のターンではありません！");
            return;
        }

        // P1がBET確定していなければ使用できない
        if (!betConfirmed1)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        // 能力を持っているか確認して消費
        if (abilityManager == null || !abilityManager.UseForceRedraw(0))
        {
            Debug.Log("強制引き直し能力を持っていません！");
            return;
        }

        if (GameSettings.IsActive[1] && !isBust2)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand2, handArea2,
                cardPrefab, cardSize, !isStand2
            );

            if (isStand2)
            {
                UpdatePoint2(false);
            }
            else
            {
                forceCardHidden2 = true;
            }
        }

        if (GameSettings.IsActive[2] && !isBust3)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand3, handArea3,
                cardPrefab, cardSize, !isStand3
            );

            if (isStand3)
            {
                UpdatePoint3(false);
            }
            else
            {
                forceCardHidden3 = true;
            }
        }

        Debug.Log("強制引き直しを発動！P2・P3にカードを配りました！");
    }

    public void ForceRedraw2()
    {
        // P2のターンでなければ使用できない
        if (turnManager.GetCurrentTurn() != 2)
        {
            Debug.Log("P2のターンではありません！");
            return;
        }

        // P2がBET確定していなければ使用できない
        if (!betConfirmed2)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        // 能力を持っているか確認して消費
        if (abilityManager == null || !abilityManager.UseForceRedraw(1))
        {
            Debug.Log("強制引き直し能力を持っていません！");
            return;
        }

        // P1に強制で1枚追加
        if (GameSettings.IsActive[0] && !isBust)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand, handArea,
                cardPrefab, cardSize, false
            );

            UpdatePoint(false);
        }

        // P3に強制で1枚追加
        if (GameSettings.IsActive[2] && !isBust3)
        {
            // スタンド済みなら表向き、まだなら裏向き
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand3, handArea3,
                cardPrefab, cardSize, !isStand3
            );

            if (isStand3)
            {
                UpdatePoint3(false);
            }
            else
            {
                forceCardHidden3 = true;
            }
        }

        Debug.Log("P2が強制引き直しを発動！P1・P3にカードを配りました！");
    }

    public void ForceRedraw3()
    {
        // P3のターンでなければ使用できない
        if (turnManager.GetCurrentTurn() != 3)
        {
            Debug.Log("P3のターンではありません！");
            return;
        }

        // P3がBET確定していなければ使用できない
        if (!betConfirmed3)
        {
            Debug.Log("先にBETを確定してください！");
            return;
        }

        // 能力を持っているか確認して消費
        if (abilityManager == null || !abilityManager.UseForceRedraw(2))
        {
            Debug.Log("強制引き直し能力を持っていません！");
            return;
        }

        // P1に強制で1枚追加
        if (GameSettings.IsActive[0] && !isBust)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand, handArea,
                cardPrefab, cardSize, false
            );

            UpdatePoint(false);
        }

        // P2に強制で1枚追加
        if (GameSettings.IsActive[1] && !isBust2)
        {
            cardManager.DrawAndDisplayCard(
                deck, cardManager.hand2, handArea2,
                cardPrefab, cardSize, false
            );

            UpdatePoint2(false);
        }

        Debug.Log("P3が強制引き直しを発動！P1・P2にカードを配りました！");
    }

    public void ForceRedrawCurrentPlayer()
    {
        int turn = turnManager.GetCurrentTurn();

        if (turn == 1)
            ForceRedraw1();
        else if (turn == 2)
            ForceRedraw2();
        else if (turn == 3)
            ForceRedraw3();
    }

    public void ActivateBustGuardCurrentPlayer()
    {
        int playerIndex = turnManager.GetCurrentTurn() - 1;

        if (abilityManager == null)
        {
            Debug.LogError("BJAbilityManagerが設定されていません！");
            return;
        }

        abilityManager.ActivateBustGuard(playerIndex);
    }


    void AutoDrawUntil17(int player)
    {
        if (player == 1)
        {
            while (cardManager.CalculatePoint(cardManager.hand) < 17)
            {
                cardManager.DrawAndDisplayCard(
                    deck, cardManager.hand, handArea,
                    cardPrefab, cardSize, false);

                UpdatePoint(false);

                if (isBust)
                {
                    NextTurn();
                    return;
                }
            }
        }
        else if (player == 2)
        {
            while (cardManager.CalculatePoint(cardManager.hand2) < 17)
            {
                cardManager.DrawAndDisplayCard(
                    deck, cardManager.hand2, handArea2,
                    cardPrefab, cardSize, false);

                UpdatePoint2(false);

                if (isBust2)
                {
                    NextTurn();
                    return;
                }
            }
        }
        else if (player == 3)
        {
            while (cardManager.CalculatePoint(cardManager.hand3) < 17)
            {
                cardManager.DrawAndDisplayCard(
                    deck, cardManager.hand3, handArea3,
                    cardPrefab, cardSize, false);

                UpdatePoint3(false);

                if (isBust3)
                {
                    NextTurn();
                    return;
                }
            }
        }

        Debug.Log("能力③：P" + player + "の自動ドロー終了！");
    }

    void CheckAutoDrawAbility(int player)
    {
        // 自動でカードを引かない
    }

    void ApplyHiddenCardAbility(int buyer)
    {
        if (buyer == 0) return;

        if (buyer == 1 && hiddenAbilityUsed1) return;
        if (buyer == 2 && hiddenAbilityUsed2) return;
        if (buyer == 3 && hiddenAbilityUsed3) return;

        // 購入者以外のカードを1枚ずつ裏向きにする
        if (buyer != 1 && GameSettings.IsActive[0] && cardManager.hand.Count > 0)
        {
            hiddenCardIndex1 = 0;
            cardManager.HideCard(cardManager.hand, handArea, hiddenCardIndex1, deck.cardBackImage);
        }

        if (buyer != 2 && GameSettings.IsActive[1] && cardManager.hand2.Count > 0)
        {
            hiddenCardIndex2 = 0;
            cardManager.HideCard(cardManager.hand2, handArea2, hiddenCardIndex2, deck.cardBackImage);
        }

        if (buyer != 3 && GameSettings.IsActive[2] && cardManager.hand3.Count > 0)
        {
            hiddenCardIndex3 = 0;
            cardManager.HideCard(cardManager.hand3, handArea3, hiddenCardIndex3, deck.cardBackImage);
        }

        if (buyer == 1) hiddenAbilityUsed1 = true;
        if (buyer == 2) hiddenAbilityUsed2 = true;
        if (buyer == 3) hiddenAbilityUsed3 = true;
    }

    void RehideAbilityCard(int player)
    {
        int buyer = abilityManager.GetAbilityUser(3);

        if (buyer == 0 || buyer == player) return;

        if (player == 1 && hiddenCardIndex1 >= 0)
        {
            cardManager.HideCard(
                cardManager.hand,
                handArea,
                hiddenCardIndex1,
                deck.cardBackImage
            );
        }
        else if (player == 2 && hiddenCardIndex2 >= 0)
        {
            cardManager.HideCard(
                cardManager.hand2,
                handArea2,
                hiddenCardIndex2,
                deck.cardBackImage
            );
        }
        else if (player == 3 && hiddenCardIndex3 >= 0)
        {
            cardManager.HideCard(
                cardManager.hand3,
                handArea3,
                hiddenCardIndex3,
                deck.cardBackImage
            );
        }
    }

    void UpdateUsedAbilityUI()
    {
        if (usedAbilityUI != null)
        {
            usedAbilityUI.UpdateUsedAbilities();
        }
    }

}
//ここから下 変更用
//a
//b
//ｃ