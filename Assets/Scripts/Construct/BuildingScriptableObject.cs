using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

[CreateAssetMenu(fileName = "BuildingScriptableObject", menuName = "ScriptableObjects/BuildingScriptableObject")]
[System.Serializable]
public class BuildingScriptableObject : ScriptableObject
{
    /*    [SerializeField] private int id;
        [SerializeField] private string Technical_name;
        [SerializeField] private string Game_name;
        [SerializeField] private List<string> type;
        [SerializeField] private List<int> level;
        [SerializeField] private List<float> power;
        [SerializeField] private List<int> shape;
        [SerializeField] private List<float> HP;
        [SerializeField] private List<float> cooldown;
        [SerializeField] private List<int> limit;
        [SerializeField] private List<float> income;*/

    [SerializeField] private BuildingClass[] buildings;

    public void SetParams(List<Dictionary<string, object>> builds)
    {
        buildings = new BuildingClass[builds.Count];
        int i = 0;
        foreach(Dictionary<string, object> dict in builds)
        {
            BuildingClass building = new BuildingClass();
            building.buildingID = int.Parse((string)dict["id"]);
            building.buildingParams = new BuildingItem();
            SetParameters(dict, building.buildingParams);
            buildings[i] = building;
            i++;
        }
        Debug.Log("buildings = " + buildings);

    }

    public void SetParameters(Dictionary<string, object> currentBuilding, BuildingItem bParameters)
    {
        if(currentBuilding.Count > 0)
        {
            bParameters.id = int.Parse((string)currentBuilding["id"]);
            bParameters.Technical_name = (string)currentBuilding["Technical_name"];
            bParameters.Game_name = (string)currentBuilding["Game_name"];
            bParameters.type = new List<string>();
            bParameters.level = new List<int>();
            bParameters.power = new List<float>();
            bParameters.shape = new List<int>();
            bParameters.HP = new List<float>();
            bParameters.cooldown = new List<float>();
            bParameters.limit = new List<int>();
            bParameters.income = new List<float>(); 
            for(int i = 1; i <= 6; i++)
            {
                Dictionary<string, object> levelDict = (Dictionary<string, object>)currentBuilding["Level " + i];
                bParameters.type.Add((string)levelDict["type"]);
                bParameters.level.Add(int.Parse((string)levelDict["level"]));
                bParameters.power.Add(float.Parse((string)levelDict["power"], new CultureInfo("en-US").NumberFormat));
                bParameters.shape.Add(int.Parse((string)levelDict["shape"]));
                bParameters.HP.Add(float.Parse((string)levelDict["HP"], new CultureInfo("en-US").NumberFormat));
                bParameters.cooldown.Add(float.Parse((string)levelDict["cooldown"], new CultureInfo("en-US").NumberFormat));
                bParameters.limit.Add(int.Parse((string)levelDict["limit"]));
                bParameters.income.Add(float.Parse((string)levelDict["income"], new CultureInfo("en-US").NumberFormat));
            }
            Debug.Log("name = " + bParameters.Technical_name);
        }
    }

    public Dictionary<string, object> GetParameters(int id)
    {
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        Debug.Log("buildings = " + buildings);
        foreach(BuildingClass b in buildings)
        {
            if(b.buildingID == id)
            {
                parameters.Add("id", b.buildingParams.id);
                parameters.Add("Technical_name", b.buildingParams.Technical_name);
                parameters.Add("Game_name", b.buildingParams.Game_name);
                parameters.Add("type", b.buildingParams.type);
                parameters.Add("level", b.buildingParams.level);
                parameters.Add("power", b.buildingParams.power);
                parameters.Add("shape", b.buildingParams.shape);
                parameters.Add("HP", b.buildingParams.HP);
                parameters.Add("cooldown", b.buildingParams.cooldown);
                parameters.Add("limit", b.buildingParams.limit);
                parameters.Add("income", b.buildingParams.income);
            }
        }

        return parameters;
    }

    /*
    public int GetID() => id;

    public string GetTechnical_name() => Technical_name;

    public string GetGame_name() => Game_name;

    public List<string> GetType() => type;

    public List<float> GetPower() => power;

    public List<float> GetHP() => HP;

    public List<float> GetCooldown() => cooldown;

    public List<int> GetLimit() => limit;

    public List<float> GetIncome() => income;*/
}
