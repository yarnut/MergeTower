using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BattleModeSwitcher : MonoBehaviour
{
    
    [SerializeField] private Transform _map;
    [SerializeField] private Text timerText;
    private int seconds = 0;
    private IBuildingMover _buildingMover;
    private List<GameObject> duplicatedBuildings;
    private DiContainer _container;
    private IBattleController _battleController;
    private IObstaclesController _obstaclesController;
    private IPlayer _player;
    [SerializeField] private EndBattleScreen _endBattleScreen;
    private bool _defeated;
    [SerializeField] private int battleCounter = 2;
    private bool battleFinished = false;
    [SerializeField] EnemiesQueueSO enemieQSO;


    [Inject]

    private void Construct(DiContainer diContainer, IBuildingMover mover, IBattleController battleController, IObstaclesController obstacleController, IPlayer player)
    {
        _buildingMover = mover;
        _container = diContainer;
        _battleController = battleController;
        _obstaclesController = obstacleController;
        _player = player;
    }

    private void Start()
    {
        battleCounter = enemieQSO.GetWavesNumberForLevel(_player.GetChoosedLevel() - 1);
        _buildingMover.OnBuildsOnFieldCountChanged += SetBattleButtonActive;
        SetBattleButtonActive(_buildingMover.GetBuildsOnFieldCount());
    }

    public void SwitchToBattleMode()
    {
        battleFinished = false;
        _battleController.ResetController();
        StartCoroutine(MoveMap(true));
        seconds = 180;
        timerText.text = seconds.ToString();
        DuplicateBuildings();
        _obstaclesController.SwitchToBattle();
        _battleController.onBattleEnd += EndBattle;
        battleCounter--;
    }

    private void DuplicateBuildings()
    {
        duplicatedBuildings = new List<GameObject>();
        foreach(Building b in _buildingMover.GetBuildings())
        {
            if (b.transform.parent.gameObject.tag != "spawn")
            {
                GameObject duplicatedBuilding = _container.InstantiatePrefab(b.gameObject, b.transform.position, Quaternion.identity, b.transform.parent);
                duplicatedBuilding.transform.SetParent(b.transform.parent, true);
                duplicatedBuilding.transform.localPosition = b.transform.localPosition;
                duplicatedBuilding.transform.localScale = b.transform.localScale;
                if (duplicatedBuilding.GetComponent<Building>().GetIsSpawn())
                {
                    _battleController.GetSpawns().Add(duplicatedBuilding.GetComponent<Spawn>());
                }
                Destroy(duplicatedBuilding.GetComponent<Building>());
                try
                {
                    duplicatedBuilding.GetComponent<Attacker>().enabled = true;
                }
                catch
                {
                    duplicatedBuilding.GetComponent<Unit>().enabled = true;
                }
                duplicatedBuildings.Add(duplicatedBuilding);
                _battleController.GetUnits().Add(duplicatedBuilding.GetComponent<Unit>());
                duplicatedBuilding.GetComponent<Unit>().onDestroyed += _battleController.CheckBattleEnd;
            }
            b.gameObject.SetActive(false);
        }
    }

    private void ReleaseDuplicatedBuildings()
    {
        foreach(GameObject b in duplicatedBuildings)
        {
            Destroy(b);
        }
        duplicatedBuildings = new List<GameObject>();
        foreach (Building b in _buildingMover.GetBuildings())
        {
            b.gameObject.SetActive(true);
        }
    }

    IEnumerator MoveMap(bool toBattle)
    {
        float movementTime = 0.5f;
        float currentTime = 0;
        Vector3 currentPos = _map.localPosition;
        Vector3 targetPos = new Vector3(0, 0, .05f);
        if (toBattle)
        {
            targetPos = new Vector3(0, -2.5f, 0.05f);
        }
        while(currentTime < movementTime)
        {
            currentTime += Time.deltaTime;
            _map.localPosition = Vector3.Lerp(currentPos, targetPos, currentTime / movementTime);
            yield return null;
        }
        if (toBattle)
        {
            _battleController.GenerateUnits();
        }
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
        seconds--;
        timerText.text = seconds.ToString();
        if(seconds <= 0)
        {
            SwitchToConstruct();
        }
        else
        {
            StartCoroutine(Delay());
        }
    }

    private void SwitchToConstruct()
    {
        ReleaseDuplicatedBuildings();
        StartCoroutine(MoveMap(false));
        _obstaclesController.SwitchToConstruct();
    }

    public void ShowEndBattleScreen()
    {
        _endBattleScreen.gameObject.SetActive(true);
        _endBattleScreen.SetUpWindow(_defeated, 30f, 5f);
    }

    public void SetBattleButtonActive(int buildingsCount)
    {
        if(buildingsCount > 0)
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
        else
        {
            gameObject.GetComponent<Button>().interactable = false;
        }
    }
    private void EndBattle(bool defeated)
    {
        if (!battleFinished)
        {
            battleFinished = true;
            _defeated = defeated;
            if (!_defeated)
            {
                print("increase player level");
                _player.increaseLevel();
            }
            if (defeated || (!defeated && battleCounter == 0))
            {
                ShowEndBattleScreen();
            }
            else
            {
                SwitchToConstruct();
            }
        }
    }
}
