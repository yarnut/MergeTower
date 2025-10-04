using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

public class BuildingsMover : MonoBehaviour, IBuildingMover
{
    [SerializeField] private List<Building> buildings = new List<Building>();
    [SerializeField] private List<Building> buildingsToMerge = new List<Building>();
    [SerializeField] private Building activeBuilding;
    private Vector3 activeBuildingStartPos;
    private bool touched = false;
    private IPlayerField field;
    private List<Cage> placesForBuilding;

    [Inject]

    private void Construct(IPlayerField playerField)
    {
        field = playerField;
    }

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
            if(b.GetBuildingType() == building.GetBuildingType() && b.GetLevel() == building.GetLevel() && building != b && b.GetLevel() < 4)
            {
                buildingsToMerge.Add(b);
                b.SetMergable(true);
            }
        }
        building.SetMovable(true);
        activeBuilding = building;
        activeBuildingStartPos = activeBuilding.transform.position;
        foreach(Cage cage in building.GetComponent<BuildingCoordinator>().GetHoldingPlaces())
        {
            cage.SetEmpty(true);
        }
    }

    private void MoveBuilding()
    {
        if(activeBuilding && (Input.touchCount > 0 || Input.GetMouseButton(0)))
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            Vector2 mousePos = mouseRay.origin;
            activeBuilding.GetComponent<BuildingCoordinator>().SetPositionRelativeSprite(new Vector3(mousePos.x, mousePos.y, activeBuilding.transform.position.z));
            CheckCloseCage();
        }
    }

    private void CheckCloseCage()
    {
        Transform zeroCage = activeBuilding.GetComponent<BuildingCoordinator>().GetZeroCage();
        float minDist = field.GetCages()[0].GetComponent<SpriteRenderer>().size.x * field.GetCages()[0].transform.lossyScale.x;
        placesForBuilding = new List<Cage>();
        field.UnShineAllCages();
        Cage cageToCheck = new Cage();
        bool cageFound = false;
        foreach (Cage cage in field.GetCages())
        {
            if(Vector2.Distance(zeroCage.position, cage.transform.position) < minDist && cage.IsEmpty())
            {
                minDist = Vector2.Distance(zeroCage.position, cage.transform.position);
                cageToCheck = cage;
                cageFound = true;
            }
        }
        if (cageFound)
        {
            CheckPlaceForBuilding(zeroCage, cageToCheck);
        }
    }

    private void CheckPlaceForBuilding(Transform zeroCage, Cage closeCage)
    {
        
        List<Cage> places = new List<Cage>();
        foreach(Cage cage in activeBuilding.GetComponent<BuildingCoordinator>().GetAdditionalCages())
        {
            if (closeCage.GetXCoord() + cage.GetXCoord() < field.GetWidth() && closeCage.GetYCoord() + cage.GetYCoord() < field.GetHeight())
            {
                Cage checkingCage = field.GetCageByCoords(closeCage.GetXCoord() + cage.GetXCoord(), closeCage.GetYCoord() + cage.GetYCoord());
                if (checkingCage.IsEmpty())
                {
                    places.Add(checkingCage);
                }
            }
        }
        if (places.Count == activeBuilding.GetComponent<BuildingCoordinator>().GetAdditionalCages().Count)
        {
            placesForBuilding.Add(closeCage);
            foreach (Cage place in places)
            {
                placesForBuilding.Add(place);
                place.SetShine(true);
            }
            closeCage.SetShine(true);
        }
    }

    private void DeactivateBuilding()
    {
        field.UnShineAllCages();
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
            foreach (Cage cage in activeBuilding.GetComponent<BuildingCoordinator>().GetHoldingPlaces())
            {
                cage.SetEmpty(false);
            }
        }
    }

    private void CheckDropPosition()
    {
        if (activeBuilding)
        {
            bool droppedClose = false;
            Building buildingToMerge = new Building();
            float minDist = field.GetCages()[0].GetComponent<SpriteRenderer>().size.x * field.GetCages()[0].transform.lossyScale.x / 2f;
            foreach (Building b in buildingsToMerge)
            {
                if (Vector2.Distance(b.GetComponent<BuildingCoordinator>().GetZeroCage().transform.position, activeBuilding.GetComponent<BuildingCoordinator>().GetZeroCage().transform.position) <= minDist)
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
            else if (placesForBuilding.Count > 0)
            {
                field.UnShineAllCages();
                activeBuilding.transform.position = placesForBuilding[0].transform.position;
                activeBuilding.transform.parent = placesForBuilding[0].transform;
                List<Cage> holdingPlaces = new List<Cage>();
                foreach(Cage place in placesForBuilding)
                {
                    place.SetEmpty(false);
                    holdingPlaces.Add(place);
                }
                activeBuilding.GetComponent<BuildingCoordinator>().SetHoldingPlaces(holdingPlaces);
            }
            else
            {
                MoveToStartPoint();
            }
            DeactivateBuilding();
        }
    }

    private void MergeBuildings(Building aBuilding, Building bBuilding)
    {
        if (buildingsToMerge.Contains(aBuilding))
        {
            buildingsToMerge.Remove(aBuilding);
        }
        RemoveBuildingFromList(aBuilding);
        bBuilding.LevelUp();
        Destroy(aBuilding.gameObject);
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
            CheckDropPosition();
        }
    }
}
