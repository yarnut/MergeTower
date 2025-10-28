using System.Collections.Generic;
using UnityEngine;

public interface IGameDataController
{
    public void IncreaseParam(string unit, string param, float newLevel);

    public Dictionary<string, Dictionary<string, float>> GetUnitsParams();

    public float calculateNextLevelDelta(string unit, string param);

    public void IncreaseLevel(string unit);

}
