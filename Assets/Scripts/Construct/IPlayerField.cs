using UnityEngine;
using System.Collections.Generic;

public interface IPlayerField
{

    public int GetWidth();

    public int GetHeight();

    public void OnCagesCreated();

    public List<Cage> GetCages();

    public Cage GetCageByCoords(int x, int y);

    public void UnShineAllCages();

    public Transform GetTransform();
}
