using System;
using UnityEngine;

public interface IBuildingMover
{
    public void AddBuildingToList(Building building);

    public void RemoveBuildingFromList(Building building);

    public event Action OnBuildingMerged;
}
