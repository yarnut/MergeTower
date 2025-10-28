using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour, ISpawnController
{
    private Dictionary<string, Dictionary<string, float>> unitsParams = new Dictionary<string, Dictionary<string, float>>();
    public event Action onBattleScreenBecome;

    private void Start()
    {
        onBattleScreenBecome.Invoke();
    }

    public void SetParams(Dictionary<string, Dictionary<string, float>> parameters)
    {
        unitsParams = parameters;
    }

    public Dictionary<string, Dictionary<string, float>> GetParams() => unitsParams; 
}
