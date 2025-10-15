using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Zenject;
using System.Collections;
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
    [SerializeField] private Transform _spawn;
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

    public Transform GetSpawn() => _spawn;

    public void SetOnBase(bool isOnBase, Transform spawn)
    {
        if (onBase && !isOnBase)
        {
            _spawn.GetComponent<Cage>().SetEmpty(true);
        }
        else if(onBase && isOnBase)
        {
            _spawn.GetComponent<Cage>().SetEmpty(false);
        }
        onBase = isOnBase;
        _spawn = spawn;
        if (onBase)
        {
            spawn.GetComponent<Cage>().SetEmpty(false);
        }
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
       // SetShine();
        if (movable)
        {
            SetHighScale(true);
            transform.position = transform.position - new Vector3(0, 0, 1f);
        }
        else
        {
            SetHighScale(false);
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.parent.position.z - .1f);
        }
    }

    public void SetMergable(bool mergable)
    {
        isMergable = mergable;
      //  SetShine();
    }

    public void SetShine()
    {
        if(isMovable || isMergable)
        {
            Color newCol;
            if (ColorUtility.TryParseHtmlString("#81D565", out newCol))
            {
                shine.GetComponent<SpriteRenderer>().color = newCol;
            }
        }
        else
        {
            shine.GetComponent<SpriteRenderer>().color = Color.white;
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
        StartCoroutine(AnimateLevelUp());
    }

    IEnumerator AnimateLevelUp()
    {
        float totalTime = .15f;
        float currentTime = 0;
        Vector3 currentScale = buildingSprite.transform.localScale;
        Vector3 targetScale = new Vector3(currentScale.x * .8f, currentScale.y / .8f, currentScale.z);
        while(currentTime < totalTime)
        {
            currentTime += Time.deltaTime;
            buildingSprite.transform.localScale = Vector3.Lerp(currentScale, targetScale, currentTime / totalTime);
            yield return null;
        }
        StartCoroutine(ReturnNormalScale());
    }

    IEnumerator ReturnNormalScale()
    {
        float totalTime = .15f;
        float currentTime = 0;
        Vector3 currentScale = buildingSprite.transform.localScale;
        Vector3 targetScale = new Vector3(currentScale.x / .8f, currentScale.y * .8f, currentScale.z);
        while (currentTime < totalTime)
        {
            currentTime += Time.deltaTime;
            buildingSprite.transform.localScale = Vector3.Lerp(currentScale, targetScale, currentTime / totalTime);
            yield return null;
        }
    }

    private void SetSprite()
    {
        buildingSprite.sprite = levelSprites[level - 1];
    }

    private void OnDestroy()
    {
        buildMover?.RemoveBuildingFromList(this);
    }

    public void OnPointerDown() 
    {
        OnTouched.Invoke(this);
    }
}
