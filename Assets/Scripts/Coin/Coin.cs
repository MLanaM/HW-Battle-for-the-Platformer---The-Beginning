using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public event Action<Coin> Collected;

    [field: SerializeField] public int Nominal { get; private set; } = 1;

    public int SpawnPositionIndex { get; private set; }

    public void SetSpawnPositionIndex(int index) =>
        SpawnPositionIndex = index;

    public void Collect() =>
        Collected?.Invoke(this);
}