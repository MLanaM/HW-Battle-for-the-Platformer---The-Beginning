using System;
using UnityEngine;

public class Drug : MonoBehaviour
{
    public int Power { get; private set; } = 30;

    public void Collect() =>
        Destroy(gameObject);
}