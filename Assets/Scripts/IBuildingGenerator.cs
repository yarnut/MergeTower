using System.Collections.Generic;
using UnityEngine;

public interface IBuildingGenerator
{
    public void SetBuildingOnSpawn(GameObject building, Transform spawn);

    public List<Transform> GetSpawns();
}
