using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.EditorTools;


[ExecuteInEditMode]
public class CSVParser : MonoBehaviour, ICSVParser
{
    [SerializeField] private TextAsset buildingsFile;
    [SerializeField] private List<Dictionary<string, object>> buildingsList;
    [SerializeField] private TextAsset levelsFile;
    [SerializeField] private List<List<List<int>>> levelsList;
    [SerializeField] private TextAsset enemieQueueFile;
    [SerializeField] private List<List<Dictionary<string, int>>> enemieQueueList;
    [SerializeField] private TextAsset buildingsQueueFile;
    [SerializeField] private Dictionary<string, int> buildingsQueueDict;
    private char lineSeperater = '\n';
    private char fieldSeperator = ';';
    [SerializeField] private List<BuildingScriptableObject> buildingsSO;
    [SerializeField] private LevelsSO levelsSO;
    [SerializeField] private EnemiesQueueSO enemiesQueueSO;
    [SerializeField] private BuildingQueueSO buildingsQueueSO;


    public void Parse()
    {
        Debug.Log("parse work");
        ReadBuildingsData();
        ReadLevelsData();
        ReadEnemyQueueData();
        ReadBuildingsQueueData();
    }

    private void ReadBuildingsQueueData()
    {
        buildingsQueueDict = new Dictionary<string, int>();
        string[] records = buildingsQueueFile.text.Split(lineSeperater);
        buildingsQueueDict = new Dictionary<string, int>();
        for(int i = 1; i < records.Length; i++)
        {
            string[] fields = records[i].Split(fieldSeperator);
            string name = fields[0];
            int percent = 0;
            if (fields[1] != "")
            {
                Debug.Log("field =" + fields[1] + "!zhp");
                Debug.Log("field =" + fields[1] + "!zhp");
                percent = int.Parse(fields[1]);
            }
            buildingsQueueDict.Add(name, percent);
        }
        buildingsQueueSO.SetParameters(buildingsQueueDict);
        EditorUtility.SetDirty(buildingsQueueSO);
    }

    private void ReadEnemyQueueData()
    {
        enemieQueueList = new List<List<Dictionary<string, int>>>();
        string[] records = enemieQueueFile.text.Split(lineSeperater);
        int h = 0;
        List<string> enemiesNames = new List<string>();
        List<Dictionary<string, int>> level = new List<Dictionary<string, int>>();
        for(int i = 0; i < records.Length; i++)
        {
            string[] fields = records[i].Split(fieldSeperator);
            if(i == 0)
            {
                for(int z = 2; z < 5; z++)
                {
                    enemiesNames.Add(fields[z]);
                    print("enemie name = " + fields[z]);
                }
            }
            else
            {
                Dictionary<string, int> wave = new Dictionary<string, int>();
                for (int z = 0; z < 5; z++)
                {
                    string field = fields[z];
                    if(z == 0)
                    {
                        if(field != "")
                        {
                            if(level.Count != 0)
                            {
                                enemieQueueList.Add(level);
                            }
                            level = new List<Dictionary<string, int>>();
                        }
                        wave = new Dictionary<string, int>();
                    }
                    else if(z > 1)
                    {
                        if(field != "")
                        {
                            wave.Add(enemiesNames[z - 2], int.Parse(field));
                        }
                        else
                        {
                            wave.Add(enemiesNames[z - 2], 0);
                        }
                    }
                }
                level.Add(wave);
            }
            if(i == records.Length - 1)
            {
                enemieQueueList.Add(level);
            }
        }
        print("level 2 wave 2 yeti archer = " + enemieQueueList[1][1]["Yeti Archer"]);
        enemiesQueueSO.SetParameters(enemieQueueList);
        EditorUtility.SetDirty(enemiesQueueSO);
    }

    private void ReadLevelsData()
    {
        levelsList = new List<List<List<int>>>();
        string[] records = levelsFile.text.Split(lineSeperater);
        List<List<int>> rows = new List<List<int>>();
        int h = 0;
        for (int l = 5; l < records.Length; l++)
        {
            string record = records[l];
            if (record.Contains("level"))
            {
                rows = new List<List<int>>();
                h = 0;
            }
            else
            {
                List<int> cages = new List<int>();
               

                string[] col = record.Split(fieldSeperator);
                for (int i = 0; i <= 6; i++)
                {
                    string field = col[i];
                    int type = int.Parse(field);
                    cages.Add(type);
                }
                rows.Add(cages);
                h++;
                if (h == 9)
                {
                    h = 0;
                    levelsList.Add(rows);
                }
            }
        }
        levelsSO.SetParameters(levelsList);
        EditorUtility.SetDirty(levelsSO);
    }

    private void ReadBuildingsData()
    {
        buildingsList = new List<Dictionary<string, object>>();
        string[] records = buildingsFile.text.Split(lineSeperater);
        List<string> keys = new List<string>();
        for (int h = 0; h < records.Length; h++)
        {
            string record = records[h];
            int i = 0;
            string[] fields = record.Split(fieldSeperator);
            List<string> fieldsList = new List<string>();
            Dictionary<string, object> building = new Dictionary<string, object>();
            Dictionary<string, object> level = new Dictionary<string, object>();
            int levelNum = 1;
            int id = 0;
            foreach (string field in fields)
            {
                if (field != "")
                {
                    if (h == 1)
                    {
                        keys.Add(field);
                    }
                    else if (h > 1)
                    {
                        if (keys[i] == "id")
                        {
                            id = int.Parse(field);
                        }
                        if (i < 3)
                        {
                            building.Add(keys[i], field);
                        }
                        else if (i >= 3 && i < 10)
                        {
                            level.Add(keys[i], field);
                        }
                        else if (i == 10)
                        {
                            level.Add(keys[i], field);
                            building.Add("Level " + levelNum, level);
                        }
                        else
                        {

                            i = 3;
                            levelNum++;
                            level = new Dictionary<string, object>();
                            level.Add(keys[i], field);
                        }
                    }
                }
                else
                {
                    break;
                }


                i++;
            }
            if (h > 1)
            {
                buildingsList.Add(building);
         //       buildingsSO[id].SetParameters(building);
                EditorUtility.SetDirty(buildingsSO[id]);
            }
        }
    }

   

    public List<Dictionary<string, object>> GetBuildingsList() => buildingsList;
}
