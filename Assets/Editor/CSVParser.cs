using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class CSVParser : MonoBehaviour, ICSVParser
{
    public TextAsset buildingsFile;
    public List<Dictionary<string, object>> buildingsList;
    private char lineSeperater = '\n';
    private char fieldSeperator = ';';
    [SerializeField] private List<BuildingScriptableObject> buildingsSO;




    public void parse()
    {
        Debug.Log("parse work");
        readBuildingsData();
    }

    private void readBuildingsData()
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
                buildingsSO[id].SetParameters(building);
                EditorUtility.SetDirty(buildingsSO[id]);
            }
        }
    }

   

    public List<Dictionary<string, object>> GetBuildingsList() => buildingsList;
}
