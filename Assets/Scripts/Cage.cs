using UnityEngine;

public class Cage : MonoBehaviour
{
    [SerializeField] private bool isEmpty = true;
    [SerializeField] private int xCoord;
    [SerializeField] private int yCoord;
    [SerializeField] private SpriteRenderer cageRenderer;

    public int GetXCoord() => xCoord;

    public int GetYCoord() => yCoord;

    public void SetCoordinates(int x, int y)
    {
        xCoord = x;
        yCoord = y;
    }

    public bool IsEmpty() => isEmpty;

    public void SetEmpty(bool empty)
    {
        isEmpty = empty;
    }

    public void SetShine(bool shining)
    {
        if (shining)
        {
            cageRenderer.color = Color.green;
        }
        else
        {
            cageRenderer.color = Color.white;
        }
    }
}
