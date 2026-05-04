using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelsScriptableObject", menuName = "ScriptableObjects/LevelsScriptableObject")]
[System.Serializable]

public class LevelsSO : ScriptableObject
{
    [SerializeField] private Levels map;

    public void SetParameters(List<List<List<int>>> levels)
    {
        map = new Levels();
        foreach (List<List<int>> level in levels)
        {
            Level mapLevel = new Level();
            foreach(List<int> row in level)
            {
                Line mapRow = new Line();
                foreach(int cage in row)
                {
                    mapRow.Cages.Add(cage);
                }
                mapLevel.Lines.Add(mapRow);
            }
            map.Items.Add(mapLevel);
        }
    }

    public List<int> GetLevel(int levelNum)
    {
        Debug.Log("level num = " + levelNum + " count = " + map.Items.Count);
        Level mapLevel = map.Items[levelNum];
        List<int> cageTypes = new List<int>();
        foreach(Line mapRow in mapLevel.Lines)
        {
            foreach(int mapCage in mapRow.Cages)
            {
                cageTypes.Add(mapCage);
            }
        }
        return cageTypes;
    }
}
