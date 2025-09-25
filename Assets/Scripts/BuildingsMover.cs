using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class BuildingsMover : MonoBehaviour, IBuildingMover
{
    [SerializeField] private List<Building> buildings = new List<Building>();
    [SerializeField] private List<Building> buildingsToMerge = new List<Building>();
    [SerializeField] private Building activeBuilding;
    private Vector3 activeBuildingStartPos;
    private bool touched = false;
    public void AddBuildingToList(Building building)
    {
        buildings.Add(building);
        building.OnTouched += ActivateBuilding;
    }

    public void RemoveBuildingFromList(Building building)
    {
        if (buildings.Contains(building))
        {
            buildings.Remove(building);
            building.OnTouched -= ActivateBuilding;
        }
    }

    private void ActivateBuilding(Building building)
    {
        buildingsToMerge = new List<Building>();
        foreach(Building b in buildings)
        {
            if(b.GetType() == building.GetType() && b.GetLevel() == building.GetLevel() && building != b)
            {
                buildingsToMerge.Add(b);
                b.SetMergable(true);
            }
        }
        building.SetMovable(true);
        activeBuilding = building;
        activeBuildingStartPos = activeBuilding.transform.position;
    }

    private void MoveBuilding()
    {
        if(activeBuilding && (Input.touchCount > 0 || Input.GetMouseButton(0)))
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            Vector2 mousePos = mouseRay.origin;
            
            activeBuilding.transform.position = new Vector3(mousePos.x, mousePos.y, activeBuilding.transform.position.z);
        }
    }

    private void DeactivateBuilding()
    {
        if (activeBuilding)
        {
            activeBuilding.SetMovable(false);
            foreach (Building b in buildingsToMerge)
            {
                b.SetMergable(false);
            }
            buildingsToMerge = null;
            activeBuilding = null;
        }
  

    }

    private void MoveToStartPoint()
    {
        if (activeBuilding)
        {
            activeBuilding.transform.position = activeBuildingStartPos;
        }
    }

    private void checkDropPosition()
    {
        if (activeBuilding)
        {
            bool droppedClose = false;
            Building buildingToMerge = new Building();
            float buildingWidth = activeBuilding.GetComponent<SpriteRenderer>().size.x * activeBuilding.transform.localScale.x;
            float buildingHeight = activeBuilding.GetComponent<SpriteRenderer>().size.y * activeBuilding.transform.localScale.y;
            float minDist = buildingWidth / 2;
            if (buildingHeight < buildingWidth)
            {
                minDist = buildingHeight / 2;
            }
            foreach (Building b in buildingsToMerge)
            {
                if (Vector2.Distance(b.transform.localPosition, activeBuilding.transform.localPosition) <= minDist)
                {
                    droppedClose = true;
                    buildingToMerge = b;
                    break;
                }
            }
            if (droppedClose)
            {
                MergeBuildings(activeBuilding, buildingToMerge);
            }
            else
            {
                MoveToStartPoint();
                DeactivateBuilding();

            }
        }

    }

    private void MergeBuildings(Building aBuilding, Building bBuilding)
    {
        if (buildingsToMerge.Contains(bBuilding))
        {
            buildingsToMerge.Remove(bBuilding);
        }
        RemoveBuildingFromList(bBuilding);
        aBuilding.transform.localPosition = bBuilding.transform.localPosition;
        aBuilding.LevelUp();
        Destroy(bBuilding.gameObject);
        DeactivateBuilding();
    }
    private void Update()
    {
        if(Input.touchCount > 0)
        {
            touched = true;
        }
        MoveBuilding();
        if(Input.GetMouseButtonUp(0) || (Input.touchCount == 0 && touched))
        {
            touched = false;
            checkDropPosition();
        }
    }

}
