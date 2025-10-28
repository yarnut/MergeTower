using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

[CreateAssetMenu(fileName = "BuildingScriptableObject", menuName = "ScriptableObjects/BuildingScriptableObject")]
[System.Serializable]
public class BuildingScriptableObject : ScriptableObject
{
    [SerializeField] private int id;
    [SerializeField] private string Technical_name;
    [SerializeField] private string Game_name;
    [SerializeField] private List<string> type;
    [SerializeField] private List<int> level;
    [SerializeField] private List<float> power;
    [SerializeField] private List<int> shape;
    [SerializeField] private List<float> HP;
    [SerializeField] private List<float> cooldown;
    [SerializeField] private List<int> limit;
    [SerializeField] private List<float> income;

    public void SetParameters(Dictionary<string, object> currentBuilding)
    {
        if(currentBuilding.Count > 0)
        {
            id = int.Parse((string)currentBuilding["id"]);
            Technical_name = (string)currentBuilding["Technical_name"];
            Game_name = (string)currentBuilding["Game_name"];
            type = new List<string>();
            level = new List<int>();
            power = new List<float>();
            shape = new List<int>();
            HP = new List<float>();
            cooldown = new List<float>();
            limit = new List<int>();
            income = new List<float>(); 
            for(int i = 1; i <= 6; i++)
            {
                Dictionary<string, object> levelDict = (Dictionary<string, object>)currentBuilding["Level " + i];
                type.Add((string)levelDict["type"]);
                level.Add(int.Parse((string)levelDict["level"]));
                power.Add(float.Parse((string)levelDict["power"], new CultureInfo("en-US").NumberFormat));
                shape.Add(int.Parse((string)levelDict["shape"]));
                HP.Add(float.Parse((string)levelDict["HP"], new CultureInfo("en-US").NumberFormat));
                cooldown.Add(float.Parse((string)levelDict["cooldown"], new CultureInfo("en-US").NumberFormat));
                limit.Add(int.Parse((string)levelDict["limit"]));
                Debug.Log("income string = " + levelDict["income"]);
                income.Add(float.Parse((string)levelDict["income"], new CultureInfo("en-US").NumberFormat));
            }
        }
    }

    public int GetID() => id;

    public string GetTechnical_name() => Technical_name;

    public string GetGame_name() => Game_name;

    public List<string> GetType() => type;

    public List<float> GetPower() => power;

    public List<float> GetHP() => HP;

    public List<float> GetCooldown() => cooldown;

    public List<int> GetLimit() => limit;

    public List<float> GetIncome() => income;
}
