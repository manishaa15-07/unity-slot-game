using System;
using System.Collections;
using UnityEngine;

/// <summary>Game flow: take the bet, decide the result, animate, pay.</summary>
public class SlotMachine : MonoBehaviour
{
    [SerializeField] private Reel[] reels;
    [SerializeField] private SlotAudio sounds;
    [SerializeField] private int startingBalance = 1000;

    private static readonly int[] Bets = { 10, 50, 100 };
    private readonly System.Random rng = new System.Random();
    private int betIndex;

    public Wallet Wallet { get; private set; }
    public int Bet => Bets[betIndex];
    public int FreeSpins { get; private set; }
    public bool IsSpinning { get; private set; }
    public bool CanSpin => !IsSpinning && (FreeSpins > 0 || Wallet.Balance >= Bet);
    public bool IsBroke => !IsSpinning && FreeSpins == 0 && Wallet.Balance < Bets[0];

    public event Action StateChanged;
    public event Action SpinStarted;
    public event Action<int, int> SpinFinished;   // winnings, free spins awarded

    private void Awake() => Wallet = new Wallet(startingBalance);

    public void ChangeBet(int step)
    {
        if (IsSpinning || FreeSpins > 0) return;  // bet is locked during free spins
        betIndex = Mathf.Clamp(betIndex + step, 0, Bets.Length - 1);
        StateChanged?.Invoke();
    }

    public void Spin()
    {
        if (CanSpin) StartCoroutine(SpinRoutine());
    }

    public void Restart()
    {
        betIndex = 0;
        Wallet.Add(startingBalance - Wallet.Balance);
        StateChanged?.Invoke();
    }

    private IEnumerator SpinRoutine()
    {
        IsSpinning = true;
        if (FreeSpins > 0) FreeSpins--;
        else Wallet.TrySpend(Bet);
        SpinStarted?.Invoke();
        StateChanged?.Invoke();
        sounds.PlaySpin();

        // The outcome is fixed here, before any animation.
        var stops = new int[reels.Length];
        var line = new SymbolData[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            stops[i] = rng.Next(reels[i].Length);
            line[i] = reels[i].SymbolAt(stops[i]);
        }

        var running = new Coroutine[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            // Hold the last reel a little longer when the first two match.
            bool suspense = i == reels.Length - 1 && line[0] == line[1];
            float duration = 1.8f + 0.45f * i + (suspense ? 0.9f : 0f);
            running[i] = StartCoroutine(reels[i].SpinTo(stops[i], 3 + i, duration, sounds.PlayStop));
        }
        foreach (var reel in running) yield return reel;

        int won = PayoutCalculator.Payout(line, Bet);
        int bonus = PayoutCalculator.IsWin(line) ? line[0].FreeSpins : 0;
        FreeSpins += bonus;
        IsSpinning = false;
        if (won > 0)
        {
            Wallet.Add(won);
            sounds.PlayWin();
        }
        SpinFinished?.Invoke(won, bonus);
        StateChanged?.Invoke();
    }
}
