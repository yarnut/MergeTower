using System;
using UnityEngine;

public class PlayerFieldGenerator : MonoBehaviour, IPlayerFieldGenerator
{
    [SerializeField] private GameObject cagePrefab;
    private int columns;
    private int rows;
    private float cageDistance;
    private float cageWidth;
    private float cageHeight;
    public event Action OnCagesGenerated;

    private void Start()
    {
        columns = GetComponent<PlayerField>().GetWidth();
        rows = GetComponent<PlayerField>().GetHeight();
        cageWidth = cagePrefab.GetComponent<SpriteRenderer>().size.x * cagePrefab.transform.localScale.x;
        cageHeight = cagePrefab.GetComponent<SpriteRenderer>().size.y * cagePrefab.transform.localScale.y;
        cageDistance = cageWidth * .05f;
        GenerateCages(CalculateStartPoint());
    }

    private Vector3 CalculateStartPoint()
    {
        
        float startX = (cageWidth * columns + cageDistance * (columns - 1)) / -2 + cageWidth / 2;
        float startY = (cageHeight * rows + cageDistance * (rows - 1)) / 2 - cageHeight / 2 + .7f;
        return new Vector3(startX, startY, transform.localPosition.z - .1f);
    }

    private void GenerateCages(Vector3 startPoint)
    {
        for(int i = 0; i < rows; i++)
        {
            for(int h = 0; h < columns; h++)
            {
                Vector3 pos = new Vector3(startPoint.x + h * (cageWidth + cageDistance), startPoint.y - i * (cageHeight + cageDistance), startPoint.z - i * .01f);
                GameObject cage = Instantiate(cagePrefab, pos, Quaternion.identity);
                cage.transform.SetParent(transform, true);
                cage.GetComponent<Cage>().SetCoordinates(h, i);
                cage.GetComponent<Cage>().SetShine(false);
            }
        }
        OnCagesGenerated.Invoke();
    }
}
