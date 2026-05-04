using System.Collections.Generic;
using System.Runtime.Serialization;
using System;

[Serializable]

public class SerDictItem
{
    public string name;
    public int value;
}

[Serializable]

class WaveEQ
{
    public SerDictClass EnemiesQ = new SerDictClass();
    
}

[Serializable]

public class SerDictClass
{
    public SerDictItem[] SerDictItems;
    public Dictionary<string, int> ToDictionary()
    {
        Dictionary<string, int> dict = new Dictionary<string, int>();
        foreach(var item in SerDictItems)
        {
            dict.Add(item.name, item.value);
        }
        return dict;
    }
}

[Serializable]
class LevelEQ
{
    public List<WaveEQ> Waves = new List<WaveEQ>();
}

[Serializable]
class LevelsEQ
{
    public List<LevelEQ> Levels = new List<LevelEQ>();
}