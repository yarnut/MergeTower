using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "BuildingQueueScriptableObject", menuName = "ScriptableObjects/BuildingQueueScriptableObject")]
[System.Serializable]

public class BuildingQueueSO : ScriptableObject
{
    [SerializeField] private SerDictItem[] buildings;

    public void SetParameters(Dictionary<string, int> builds)
    {
        buildings = new SerDictItem[builds.Keys.Count];
        int i = 0;
        foreach (string bName in builds.Keys)
        {

            buildings[i] = new SerDictItem();
            buildings[i].name = bName;
            buildings[i].value = builds[bName];
            i++;
        }
    }

    public Dictionary<string, int> GetParameters()
    {
        Dictionary<string, int> builds = new Dictionary<string, int>();
        foreach (SerDictItem item in buildings)
        {
            builds.Add(item.name, item.value);
        }
        return builds;
    }
}
