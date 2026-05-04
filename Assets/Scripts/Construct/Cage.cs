using UnityEngine;

public class Cage : MonoBehaviour
{
    [SerializeField] private bool isEmpty = true;
    [SerializeField] private int xCoord;
    [SerializeField] private int yCoord;
    [SerializeField] private SpriteRenderer cageRenderer;
    [SerializeField] private Color blueColor;
    [SerializeField] private Color greenColor;
    [SerializeField] private Color redColor;
    [SerializeField] private int type;

    public int GetType() => type;

    public void SetType(int cageType)
    {
        type = cageType;
    }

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
            cageRenderer.color = greenColor;
        }
        else
        {
            cageRenderer.color = blueColor;
        }
    }

    public void SetBlockShine(bool shining)
    {
        if (shining)
        {
            cageRenderer.color = redColor;
        }
        else
        {
            cageRenderer.color = blueColor;
        }
    }
}
