using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Zenject;
using System.Collections;
public class Building : MonoBehaviour
{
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
    [SerializeField] private bool isSpawn;
    [SerializeField] private BuildingScriptableObject scriptableObject;

    [SerializeField] private int id;
    [SerializeField] private string Technical_name;
    [SerializeField] private string Game_name;
    [SerializeField] private string type;
    [SerializeField] private int level = 1;
    [SerializeField] private float power;
    [SerializeField] private float HP;
    [SerializeField] private float cooldown;
    [SerializeField] private int limit;
    [SerializeField] private float income;

    [Inject]

    private void Construct(IBuildingMover mover)
    {
        buildMover = mover;
    }

    private void Awake()
    {
     //   scriptableObject = Resources.Load<BuildingScriptableObject>("BuildingsSO/" + id.ToString());
    }

    public int GetID() => id;

    public bool GetIsSpawn() => isSpawn;

    public BuildingScriptableObject GetScriptableObject() => scriptableObject;

    private void Start()
    {
        buildMover.AddBuildingToList(this);
        lowScale = transform.localScale;
        highScale = new Vector3(lowScale.x / .8f, lowScale.y / .8f, lowScale.z);
        SetParams();
    }

    private void SetParams()
    {
        int l = level - 1;
        Dictionary<string, object> parameters = scriptableObject.GetParameters(id);

     //   string strID = (string)parameters["id"];
        id = (int)parameters["id"];
        print("tech name = " + parameters["Technical_name"]);
        Technical_name = (string)parameters["Technical_name"];
        Game_name = (string)parameters["Game_name"];
        type = ((List<string>)parameters["type"])[l];
        power = ((List<float>)parameters["power"])[l];
        HP = ((List<float>)parameters["HP"])[l];
        cooldown = ((List<float>)parameters["cooldown"])[l];
        limit = ((List<int>)parameters["limit"])[l];
        income = ((List<float>)parameters["income"])[l];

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
        SetParams();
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
