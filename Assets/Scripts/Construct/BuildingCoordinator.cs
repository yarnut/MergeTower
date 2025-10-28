using System.Collections.Generic;
using UnityEngine;

public class BuildingCoordinator : MonoBehaviour
{
    [SerializeField] private List<Cage> additionalCages;
    [SerializeField] private Transform zeroCage;
    [SerializeField] private Transform sprite;
    [SerializeField] private List<Cage> holdingPlaces;


    public List<Cage> GetHoldingPlaces() => holdingPlaces;

    public void SetHoldingPlaces(List<Cage> places)
    {
        holdingPlaces = places;
    }

    public Transform GetZeroCage() => zeroCage;

    public List<Cage> GetAdditionalCages() => additionalCages;

    public Transform GetSprite() => sprite;

    public void SetLocalPositionRelativeSprite(Vector3 pos)
    {
        transform.localPosition = pos - new Vector3(sprite.localPosition.x * transform.localScale.x, sprite.localPosition.y * transform.localScale.y, 0);
    }

    public void SetPositionRelativeSprite(Vector3 pos)
    {
        transform.position = pos - new Vector3(sprite.localPosition.x * transform.lossyScale.x, sprite.localPosition.y * transform.lossyScale.y, 0);
    }
}
