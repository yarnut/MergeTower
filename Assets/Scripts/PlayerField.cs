using UnityEngine;
using System.Collections.Generic;
public class PlayerField : MonoBehaviour, IPlayerField
{
    [SerializeField] private List<Cage> Cages;
    [SerializeField] private int width;
    [SerializeField] private int height;

    public int GetWidth() => width;

    public int GetHeight() => height;

    public Transform GetTransform() => transform;

    public List<Cage> GetCages() => Cages;

    public void OnCagesCreated()
    {
        foreach(Cage cage in transform.GetComponentsInChildren<Cage>())
        {
            Cages.Add(cage);
        }
    }

    public Cage GetCageByCoords(int x, int y)
    {
        int index = y * width + x;
        return Cages[index];
    }

    public void UnShineAllCages()
    {
        foreach(Cage cage in Cages)
        {
            cage.SetShine(false);
        }
    }
}
