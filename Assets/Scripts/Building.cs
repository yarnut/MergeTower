using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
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
    [SerializeField] private bool onBase;
    private IBuildingMover buildMover;
    public event Action<Building> OnTouched;
    [SerializeField] private Vector3 lowScale;
    [SerializeField] private Vector3 highScale;
    [SerializeField] private List<Sprite> levelSprites;
    [SerializeField] private SpriteRenderer buildingSprite;

    [Inject]

    private void Construct(IBuildingMover mover)
    {
        buildMover = mover;
    }

    private void Start()
    {
        buildMover.AddBuildingToList(this);
        lowScale = transform.localScale;
        highScale = new Vector3(lowScale.x / .8f, lowScale.y / .8f, lowScale.z);
    }

    public void SetHighScale(bool high)
    {
        if (transform.parent.gameObject.tag == "spawn")
        {
            if (high)
            {
                transform.localScale = highScale;
            }
            else
            {
                transform.localScale = lowScale;
            }
        }
    }

    public void SetType(string type)
    {
        id = type;
        SetView();
    }

    public string GetBuildingType() => id;

    public int GetLevel() => level;

    public bool GetOnBase() => onBase;

    public void SetOnBase(bool isOnBase)
    {
        onBase = isOnBase;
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
        if (movable)
        {
            SetHighScale(true);
        }
        else
        {
            SetHighScale(false);   
        }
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
        SetSprite();
    }

    private void SetSprite()
    {
        buildingSprite.sprite = levelSprites[level - 1];
    }

    private void OnDestroy()
    {
        buildMover?.RemoveBuildingFromList(this);
    }
}
