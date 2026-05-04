using System.Collections.Generic;
using System.Runtime.Serialization;
using System;

[Serializable]

class SerializableList : ISerializable
{
    List<int> row;

    public SerializableList(List<int> v)
    {
        this.row = v;
    }

    public SerializableList(SerializationInfo info, StreamingContext context)
    {
        var c0 = (int)info.GetValue("0", typeof(int));
        row = new List<int>();
        row.Add(c0);
    }

    public void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        info.AddValue("0", row[0]);
    }

    public static implicit operator List<int>(SerializableList p)
    {
        return p.row;
    }

    public static implicit operator SerializableList(List<int> v)
    {
        return new SerializableList(v);
    }
}

[Serializable]
class Line
{
    public List<int> Cages = new List<int>();
}

[Serializable]
class Level
{
    public List<Line> Lines = new List<Line>();
}

[Serializable]
class Levels
{
    public List<Level> Items = new List<Level>();
}