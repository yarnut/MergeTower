using System.Collections.Generic;
using System;

[Serializable]

public class SerDictItem
{
    public string name;
    public int value;
}



[Serializable]

public class SerDictClass
{
    public SerDictItem[] SerDictItems;
    public Dictionary<string, int> ToDictionary()
    {
        Dictionary<string, int> dict = new Dictionary<string, int>();
        foreach (var item in SerDictItems)
        {
            dict.Add(item.name, item.value);
        }
        return dict;
    }
}


