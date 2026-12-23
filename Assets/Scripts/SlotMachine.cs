using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlotMachine : MonoBehaviour
{
    private const string CreditsKey = "credits";

    [SerializeField] private Reel[] reels;
    [SerializeField] private SymbolData[] symbols;
    [SerializeField] private SlotHud hud;
    [SerializeField] private SlotAudio sfx;
    [SerializeField] private Animator winAnimator;

    [SerializeField] private int[] bets = { 10, 50, 100 };
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private float firstStopTime = 1.6f;
    [SerializeField] private float stopGap = 0.5f;

    private readonly System.Random rng = new System.Random();
    private int credits, betIndex;
    private bool spinning;

    private int Bet => bets[betIndex];

    private void Start()
    {
        foreach (Reel reel in reels)
        {
            List<SymbolData> strip = BuildStrip();
            reel.Init(strip, rng.Next(strip.Count));
        }

        hud.SpinPressed += TrySpin;
        hud.BetChanged += ChangeBet;
        hud.RestartPressed += Restart;

        credits = PlayerPrefs.GetInt(CreditsKey, startingCredits);
        hud.SetMessage("PULL THE LEVER");
        hud.Refresh(credits, Bet);
        CheckBroke();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            TrySpin();
    }

    private List<SymbolData> BuildStrip()
    {
        var strip = new List<SymbolData>();
        foreach (SymbolData symbol in symbols)
        {
            for (int i = 0; i < symbol.weight; i++)
                strip.Add(symbol);
        }

        for (int i = strip.Count - 1; i > 0; i--) // Fisher-Yates shuffle
        {
            int j = rng.Next(i + 1);
            (strip[i], strip[j]) = (strip[j], strip[i]);
        }

        return strip;
    }

    private void ChangeBet(int step)
    {
        if (spinning) return;
        betIndex = Mathf.Clamp(betIndex + step, 0, bets.Length - 1);
        hud.Refresh(credits, Bet);
    }

    private void TrySpin()
    {
        if (spinning) return;

        if (credits < Bet)
        {
            hud.SetMessage("NOT ENOUGH CREDITS");
            CheckBroke();
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        spinning = true;
        credits -= Bet;

        // The outcome is fixed here; the animation only reveals it
        var stops = new int[reels.Length];
        for (int i = 0; i < reels.Length; i++)
            stops[i] = rng.Next(reels[i].Length);

        int payout = Evaluate(stops);

        // Saved now, so closing mid-spin cannot lose a win
        PlayerPrefs.SetInt(CreditsKey, credits + payout);
        PlayerPrefs.Save();

        hud.Refresh(credits, Bet);
        hud.SetSpinning(true);
        hud.SetMessage("SPINNING...");
        sfx.PlaySpin();

        var running = new Coroutine[reels.Length];
        for (int i = 0; i < reels.Length; i++)
            running[i] = StartCoroutine(reels[i].Spin(stops[i], firstStopTime + i * stopGap));

        foreach (Coroutine spin in running)
        {
            yield return spin;
            sfx.PlayStop();
        }

        credits += payout;
        hud.Refresh(credits, Bet);
        hud.SetMessage(payout > 0 ? $"YOU WIN {payout}!" : "TRY AGAIN");
        sfx.PlayResult(payout > 0);

        if (payout > 0 && winAnimator != null)
            winAnimator.SetTrigger("Win");

        hud.SetSpinning(false);
        spinning = false;
        CheckBroke();
    }

    private int Evaluate(int[] stops)
    {
        SymbolData first = reels[0].SymbolAt(stops[0]);
        for (int i = 1; i < reels.Length; i++)
        {
            if (reels[i].SymbolAt(stops[i]) != first)
                return 0;
        }
        return Bet * first.multiplier;
    }

    private void CheckBroke()
    {
        while (betIndex > 0 && credits < Bet)
            betIndex--;

        hud.Refresh(credits, Bet);
        if (credits < bets[0])
            hud.ShowPopup(true);
    }

    private void Restart()
    {
        credits = startingCredits;
        PlayerPrefs.SetInt(CreditsKey, credits);
        PlayerPrefs.Save();
        hud.SetMessage("PULL THE LEVER");
        hud.Refresh(credits, Bet);
    }
}