using UnityEngine;
using System.Collections.Generic;
public class PlayerField : MonoBehaviour, IPlayerField
{
    [SerializeField] private List<Cage> Cages;

    public List<Cage> GetCages() => Cages;

    public void OnCagesCreated()
    {
        foreach(Cage cage in transform.GetComponentsInChildren<Cage>())
        {
            Cages.Add(cage);
        }
    }
}
