using UnityEngine;

/// <summary>One reel symbol and its reward.</summary>
public class SymbolData : ScriptableObject
{
    [SerializeField] private Sprite sprite;
    [SerializeField] private int payout;      // multiplier of the bet
    [SerializeField] private int freeSpins;

    public Sprite Sprite => sprite;
    public int Payout => payout;
    public int FreeSpins => freeSpins;
}
