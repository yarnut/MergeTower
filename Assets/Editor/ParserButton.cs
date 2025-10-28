using UnityEngine;
using System.Collections;
using UnityEditor;

[CustomEditor(typeof(CSVParser))]
public class ParserButton : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CSVParser myScript = (CSVParser)target;
        if (GUILayout.Button("Parse"))
        {
            myScript.parse();
        }
    }

}