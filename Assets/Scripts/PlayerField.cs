using UnityEngine;
using System.Collections.Generic;
public class PlayerField : MonoBehaviour, IPlayerField
{
    [SerializeField] private List<Cage> Cages;

    public List<Cage> GetCages()
    {
        return Cages;
    }
    public void OnCagesCreated()
    {
        print("fill cages list");
        foreach(Cage cage in transform.GetComponentsInChildren<Cage>())
        {
            Cages.Add(cage);
        }
    }
}
