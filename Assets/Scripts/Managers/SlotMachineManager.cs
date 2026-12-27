
using System.Collections;
using UnityEngine;
using TMPro;

public class SlotMachineManager : MonoBehaviour
{
    [Header("Reels")]
    public ReelController[] reels;

    [Header("Available Symbols")]
    public Sprite[] symbols;

    [Header("Game Settings")]
    public int balance = 1000;
    public int spinCost = 10;
    public int winPayout = 100;

    [Header("UI")]
    public TMP_Text balanceText;
    public TMP_Text resultText;

    private bool isSpinning = false;

    private void Start()
    {
        UpdateBalanceUI();

        if (resultText != null)
        {
            resultText.text = "PRESS SPIN TO PLAY";
        }
    }

    private void Update()
    {
        // Press Space to test the slot machine.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartSpin();
        }
    }

   public void StartSpin()
{
    if (isSpinning)
        return;

    if (balance < spinCost)
    {
        if (resultText != null)
        {
            resultText.text = "NOT ENOUGH CREDITS!";
        }

        return;
    }

    StartCoroutine(SpinAllReels());
}

    private IEnumerator SpinAllReels()
    {
        isSpinning = true;

        balance -= spinCost;
        UpdateBalanceUI();

        if (resultText != null)
        {
            resultText.text = "SPINNING...";
        }

        Debug.Log("Spin started! Balance: " + balance);

        // Start each reel with a slight delay.
        for (int i = 0; i < reels.Length; i++)
        {
            StartCoroutine(reels[i].Spin(2f + (i * 0.6f), symbols));
            yield return new WaitForSeconds(0.35f);
        }

        // Wait until the longest reel has finished.
        yield return new WaitForSeconds(3.5f);

        CheckWin();

        isSpinning = false;
    }

    private void CheckWin()
    {
        int firstResult = reels[0].ResultIndex;

        bool isWinner = true;

        for (int i = 1; i < reels.Length; i++)
        {
            if (reels[i].ResultIndex != firstResult)
            {
                isWinner = false;
                break;
            }
        }

        if (isWinner)
        {
            balance += winPayout;

            if (resultText != null)
            {
                resultText.text = "JACKPOT! YOU WON " + winPayout + "!";
            }

            Debug.Log("JACKPOT! You won " + winPayout);
        }
        else
        {
            if (resultText != null)
            {
                resultText.text = "NO WIN! TRY AGAIN.";
            }

            Debug.Log("No win! Try again.");
        }

        UpdateBalanceUI();

        Debug.Log("Current Balance: " + balance);
    }

    private void UpdateBalanceUI()
    {
        if (balanceText != null)
        {
            balanceText.text = "BALANCE: " + balance;
        }
    }
}
