using System.Collections.Generic;
using UnityEngine;
using System.Linq;


public class GameDataController : MonoBehaviour, IGameDataController
{
    private Dictionary<string, Dictionary<string, float>> baseParams;
    private Dictionary<string, Dictionary<string, float>> unitsParams = new Dictionary<string, Dictionary<string, float>>();

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        SetBaseParams();
        if(unitsParams.Count == 0)
        {
            LoadDefaults();
        }
    }

    public Dictionary<string, Dictionary<string, float>> GetUnitsParams() => unitsParams;

    private void SetBaseParams()
    {
        baseParams = new Dictionary<string, Dictionary<string, float>>();

        Dictionary<string, float> soldierParams = new Dictionary<string, float>();
        soldierParams.Add("level", 1);
        soldierParams.Add("HP", 150f);
        soldierParams.Add("Attack", 21.4f);
        baseParams.Add("Soldier", soldierParams);

        Dictionary<string, float> gunnerParams = new Dictionary<string, float>();
        gunnerParams.Add("level", 1);
        gunnerParams.Add("HP", 42.9f);
        gunnerParams.Add("Attack", 26.8f);
        baseParams.Add("Gunner", gunnerParams);

        Dictionary<string, float> dogParams = new Dictionary<string, float>();
        dogParams.Add("level", 1);
        dogParams.Add("HP", 241f);
        dogParams.Add("Attack", 16.1f);
        baseParams.Add("Dog", dogParams);
    }

    private void LoadDefaults()
    {
        unitsParams = baseParams.ToDictionary(entry => entry.Key, entry => entry.Value);
    }

    public void IncreaseLevel(string unit) 
    {
        float newLevel = unitsParams[unit]["level"] + 1;
        unitsParams[unit]["level"] = newLevel;
        IncreaseParam(unit, "HP", newLevel);
        IncreaseParam(unit, "Attack", newLevel);
    }

    public void IncreaseParam(string unit, string param, float newLevel)
    {
        unitsParams[unit][param] = baseParams[unit][param] * Mathf.Pow(1.08f, newLevel - 1f);
    }

    public float calculateNextLevelDelta(string unit, string param)
    {
        float newLevel = unitsParams[unit]["level"] + 1;
        float currentValue = unitsParams[unit][param];
        float nextValue = baseParams[unit][param] * Mathf.Pow(1.08f, newLevel - 1f);
        float delta = nextValue - currentValue;
        return delta;
    }
}
