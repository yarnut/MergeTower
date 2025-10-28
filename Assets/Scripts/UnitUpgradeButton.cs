using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
using Zenject;

public class UnitUpgradeButton : MonoBehaviour
{
    [SerializeField] private Text currentLevelText;
    [SerializeField] private Image unitIcon;
    [SerializeField] private Image arrow;
    [SerializeField] private string type;
    [SerializeField] private Sprite soldierSprite;
    [SerializeField] private Sprite gunnerSprite;
    [SerializeField] private Sprite dogSprite;
    [SerializeField] private UpgradePanel upgradePanel;

    private IGameDataController gameDataController;

    [Inject]

    private void Construct(IGameDataController controller)
    {
        gameDataController = controller;
    }

    public string GetUnitType() => type;

    private void Start()
    {
        SetUpButton();
    }

    private void SetUpButton()
    {
        currentLevelText.text = gameDataController.GetUnitsParams()[type]["level"].ToString();
        if(type == "Soldier")
        {
            unitIcon.sprite = soldierSprite;
        }
        else if(type == "Gunner")
        {
            unitIcon.sprite = gunnerSprite;
        }
        else
        {
            unitIcon.sprite = dogSprite;
        }
    }

    public void SetArrowActive(bool active)
    {
        arrow.gameObject.SetActive(active);   
    }

    public void ChooseUnit()
    {
        upgradePanel.SetType(type);
    }
}
