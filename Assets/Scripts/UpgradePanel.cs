using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField] private Text unitName;
    [SerializeField] private Image unitIcon;
    [SerializeField] private Text healthValue;
    [SerializeField] private Text damageValue;
    [SerializeField] private Text healthDelta;
    [SerializeField] private Text damageDelta;
    [SerializeField] private Text levelText;
    [SerializeField] private Text levelDescriptionText;
    [SerializeField] private Image nextUnitIcon;
    [SerializeField] private RectTransform progressBar;
    [SerializeField] private Sprite soldierSprite;
    [SerializeField] private Sprite gunnerSprite;
    [SerializeField] private Sprite dogSprite;
    [SerializeField] private Text priceText;
    [SerializeField] private float price = 50;
    [SerializeField] private float hardPrice = 5;
    [SerializeField] private Sprite softPriceIcon;
    [SerializeField] private Sprite hardPriceIcon;
    [SerializeField] private Image currencyIcon;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private List<UnitUpgradeButton> unitUpgradeButtons;
    private IGameDataController gameDataController;
    private IPlayer _player;
    private bool forSoft = true;
    private string unitType;

    [Inject]

    private void Construct(IGameDataController controller, IPlayer player)
    {
        gameDataController = controller;
        _player = player;
    }

    private void OnEnable()
    {
        SetUpPanel("Soldier");
    }

    public void SetType(string type)
    {
        unitType = type;
        SetUpPanel(unitType);
    }

    public void SetUpPanel(string type)
    {
        SetUpUnitsButtons();
        unitType = type;
        unitName.text = type;
        if (type == "Soldier")
        {
            unitIcon.sprite = soldierSprite;
        }
        else if (type == "Gunner")
        {
            unitIcon.sprite = gunnerSprite;
        }
        else
        {
            unitIcon.sprite = dogSprite;
        }
        healthValue.text = gameDataController.GetUnitsParams()[type]["HP"].ToString("0.0");
        damageValue.text = gameDataController.GetUnitsParams()[type]["Attack"].ToString("0.0");
        healthDelta.text = gameDataController.calculateNextLevelDelta(type, "HP").ToString("0.0");
        damageDelta.text = gameDataController.calculateNextLevelDelta(type, "Attack").ToString("0.0");
        moveProgressBar(type);
        upgradeButton.gameObject.SetActive(true);
        bool upgradeAvailable = true;
        if (gameDataController.GetUnitsParams()[type]["level"] >= _player.GetLevel())
        {
            upgradeAvailable = false;
        }
        if (_player.GetGoldAmount() >= price && upgradeAvailable)
        {
            priceText.text = price.ToString();
            currencyIcon.sprite = softPriceIcon;
            forSoft = true;
        }
        else if(_player.GetGoldAmount() < price && _player.GetGemsAmount() >= hardPrice && upgradeAvailable)
        {
            priceText.text = hardPrice.ToString();
            currencyIcon.sprite = hardPriceIcon;
            forSoft = false;
        }
        else
        {
            upgradeButton.gameObject.SetActive(false);
        }
    }

    private void moveProgressBar(string type)
    {
        float percent = gameDataController.GetUnitsParams()[type]["level"] / 30;
        progressBar.anchoredPosition = new Vector2(progressBar.sizeDelta.x * percent, 0);
        levelText.text = "LEVEL " + gameDataController.GetUnitsParams()[type]["level"].ToString();
        if(gameDataController.GetUnitsParams()[type]["level"] >= _player.GetLevel())
        {
            levelDescriptionText.gameObject.SetActive(true);
            levelDescriptionText.text = "Reach level " + (gameDataController.GetUnitsParams()[type]["level"] + 1) + " to upgrade this unit.";
        }
        else
        {
            levelDescriptionText.gameObject.SetActive(false);
        }
    }

    public void UpgradeUnit()
    {
        if (forSoft)
        {
            _player.ChangeGoldAmount(-price);
        }
        else
        {
            _player.ChangeGemsAmount(-hardPrice);
        }
        gameDataController.IncreaseLevel(unitType);
        SetUpPanel(unitType);
    }

    public void SetUpUnitsButtons()
    {
        foreach(UnitUpgradeButton b in unitUpgradeButtons)
        {
            string type = b.GetUnitType();
            print("level " + type + " = " + gameDataController.GetUnitsParams()[type]["level"]);
            if(gameDataController.GetUnitsParams()[type]["level"] >= _player.GetLevel())
            {
                b.SetArrowActive(false);
            }
            else
            {
                b.SetArrowActive(true);
            }
        }
    }
}
