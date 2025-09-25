using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Zenject;
public class Building : MonoBehaviour
{
    [SerializeField] private string id;
    [SerializeField] private int level = 1;
    [SerializeField] private float power;
    [SerializeField] private Text levelText;
    [SerializeField] private bool isMovable;
    [SerializeField] private bool isMergable;
    [SerializeField] private GameObject shine;
    private IBuildingMover buildMover;
    public event Action<Building> OnTouched;



    [Inject]

    private void Construct(IBuildingMover mover)
    {

        buildMover = mover;
    }

    private void Start()
    {
        buildMover.AddBuildingToList(this);
    }
    public void SetType(string type)
    {
        id = type;
        SetView();
    }

    public string GetType()
    {
        return id;
    }

    public int GetLevel()
    {
        return level;
    }
    void SetView()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if(id == "Tower")
        {
            renderer.color = Color.green;
        }
        else if(id == "Cannon")
        {
            renderer.color = Color.red;
        }
        else if(id == "ArcherTower")
        {
            renderer.color = Color.blue;
        }
    }

    public void SetMovable(bool movable)
    {
        isMovable = movable;
        SetShine();
    }

    public void SetMergable(bool mergable)
    {
        isMergable = mergable;
        SetShine();
    }

    public void SetShine()
    {
        if(isMovable || isMergable)
        {
            shine.SetActive(true);
        }
        else
        {
            shine.SetActive(false);
        }
    }

    private void OnMouseDown()
    {
        OnTouched.Invoke(this);
    }

    public void LevelUp()
    {
        level += 1;
        levelText.text = level.ToString();
    }
}
