using UnityEngine;
using System.Collections.Generic;

public interface IPlayerField
{
    public void OnCagesCreated();
    public List<Cage> GetCages();
}
