using UnityEngine;

[CreateAssetMenu(menuName = "Slot/Symbol")]
public class SymbolData : ScriptableObject
{
    public Sprite sprite;
    [Min(1)] public int weight = 1;     // copies on each reel strip
    [Min(0)] public int multiplier = 1; // payout = bet x multiplier
}