using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTreasureInventory : MonoBehaviour
{
    private List<string> collectedTreasures = new List<string>();

    public int TreasureCount => collectedTreasures.Count;

    public bool HasTreasure => TreasureCount > 0;
    public int TotalTreasureValue { get; private set; }

    public event Action<int> TreasureCollected;


    public void CollectTreasure(string treasureName, int treasureValue)
    {
        collectedTreasures.Add(treasureName);

        TotalTreasureValue += treasureValue;

        Debug.Log(
            "Got the " + treasureName +
            " | Value: " + treasureValue +
            " | Total: " + TotalTreasureValue
        );

        TreasureCollected?.Invoke(TreasureCount);
    }
}


