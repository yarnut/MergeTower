using System;
using System.Collections.Generic;
using UnityEngine;

public interface IBuildingMover
{
    public void AddBuildingToList(Building building);

    public void RemoveBuildingFromList(Building building);

    public event Action OnBuildingMerged;

    public List<Building> GetBuildings();

    public event Action<int> OnBuildsOnFieldCountChanged;

    public int GetBuildsOnFieldCount();
}
