using System.Collections.Generic;
using System;


[Serializable]

public class BuildingItem
{
    public int id;
    public string Technical_name;
    public string Game_name;
    public List<string> type;
    public List<int> level;
    public List<float> power;
    public List<int> shape;
    public List<float> HP;
    public List<float> cooldown;
    public List<int> limit;
    public List<float> income;
}



[Serializable]

public class BuildingClass
{
    public int buildingID;
    public BuildingItem buildingParams;
    /*    public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            foreach (var item in buildingItems)
            {
                dict.Add(item.name, item.value);
            }
            return dict;
        }*/
}