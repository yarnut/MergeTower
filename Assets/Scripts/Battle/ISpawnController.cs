using System.Collections.Generic;
using UnityEngine;
using System;

public interface ISpawnController
{
    public event Action onBattleScreenBecome;

    public void SetParams(Dictionary<string, Dictionary<string, float>> parameters);

    public Dictionary<string, Dictionary<string, float>> GetParams();
}
