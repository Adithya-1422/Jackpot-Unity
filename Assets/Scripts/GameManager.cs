using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("Slot Symbols")]
    [SerializeField] private Sprite[] symbols;

    [Header("UI References")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private WinCelebration winCelebration;

    [Header("Lever References")]
    [SerializeField] private Button leverButton;
    [SerializeField] private LeverController leverController;
    [SerializeField] private AudioManager audioManager;

    [Header("Game Settings")]
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private int spinCost = 10;

    private int credits;
    private bool isSpinning;

    private void Start()
    {
        credits = startingCredits;
        UpdateBalance();

        resultText.text = "Match 3 symbols to win!";

        spinButton.onClick.AddListener(Spin);
        resetButton.onClick.AddListener(ResetGame);

        if (leverButton != null)
            leverButton.onClick.AddListener(Spin);

        SetControls(credits >= spinCost);
    }

    public void Spin()
    {
        if (isSpinning || credits < spinCost)
            return;

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;
        resetButton.interactable = false;
        SetControls(false);
        // Play sound when the spin begins.
if (audioManager != null)
    audioManager.PlaySpin();

        // Animate the lever regardless of which button is used.
        if (leverController != null)
            leverController.PullLever();

        credits -= spinCost;
        UpdateBalance();

        resultText.text = "Spinning...";
        resultText.color = Color.yellow;

        int[] results = new int[reels.Length];

        // Generate independent random outcomes.
        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = Random.Range(0, symbols.Length);
        }

        // Spin reels with staggered stopping times.
        for (int i = 0; i < reels.Length; i++)
        {
            StartCoroutine(reels[i].Spin(
                symbols, results[i], 1.5f + i * 0.6f));
        }

        bool anySpinning;

        do
        {
            yield return null;
            anySpinning = false;

            foreach (ReelController reel in reels)
            {
                if (reel.IsSpinning)
                    anySpinning = true;
            }

        } while (anySpinning);

        int payout = CalculatePayout(results);

        if (payout > 0)
        {
            credits += payout;
            // Play winning sound.
if (audioManager != null)
    audioManager.PlayWin();

            resultText.text = results[0] == 0
                ? "JACKPOT! +" + payout + " Credits"
                : "YOU WIN! +" + payout + " Credits";

            resultText.color = new Color(1f, 0.84f, 0f);

// Play the winning text animation.
if (winCelebration != null)
{
    yield return StartCoroutine(
        winCelebration.Celebrate());
}
        }
        else
        {
            resultText.text = "No Match! Try Again.";
            resultText.color = Color.white;
        }

        UpdateBalance();

        isSpinning = false;
        resetButton.interactable = true;
        SetControls(credits >= spinCost);

        if (credits < spinCost)
        {
            resultText.text = "Insufficient Credits!";
            resultText.color = Color.red;
        }
    }

    private int CalculatePayout(int[] results)
    {
        if (results.Length != 3)
            return 0;

        // All three symbols must match.
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != results[0])
                return 0;
        }

        switch (results[0])
        {
            case 0: return 500; // Seven
            case 1: return 100; // Cherry
            case 2: return 150; // Bell
            case 3: return 250; // BAR
            default: return 0;
        }
    }
    public void ResetGame()
{
    // Prevent resetting during an active spin.
    if (isSpinning)
        return;

    credits = startingCredits;

    UpdateBalance();

    resultText.text = "Game Reset! Ready to Spin.";
    resultText.color = Color.white;

    SetControls(credits >= spinCost);
    resetButton.interactable = true;
}

    private void UpdateBalance()
    {
        balanceText.text = "CREDITS: " + credits;
    }

    // Prevent either control from triggering overlapping spins.
    private void SetControls(bool enabled)
    {
        spinButton.interactable = enabled;

        if (leverButton != null)
            leverButton.interactable = enabled;
    }

    private void OnDestroy()
    {
        if (resetButton != null)
    resetButton.onClick.RemoveListener(ResetGame);
        if (spinButton != null)
            spinButton.onClick.RemoveListener(Spin);

        if (leverButton != null)
            leverButton.onClick.RemoveListener(Spin);
    }
}
