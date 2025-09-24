using UnityEngine;

public class Cage : MonoBehaviour
{
    [SerializeField] private bool isEmpty = true;

    public bool IsEmpty { get { return isEmpty; } }

    public void SetEmpty(bool empty)
    {
        isEmpty = empty;
    }
}
