using UnityEngine;

public struct PlayerHealtChanged
{
    public float Current { get; }
    public float Max {  get; }

    public PlayerHealtChanged(float current, float max)
    {
        Current = current;
        Max = max;
    }
}
