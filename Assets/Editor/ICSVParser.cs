using UnityEngine;
using System.Collections.Generic;

public interface ICSVParser
{
    public List<Dictionary<string, object>> GetBuildingsList();
}
