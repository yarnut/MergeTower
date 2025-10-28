using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class BottomMenuController : MonoBehaviour
{
    [SerializeField] private BottomMenuButton shopButton;
    [SerializeField] private BottomMenuButton medalButton;
    [SerializeField] private BottomMenuButton battleMenuButton;
    [SerializeField] private BottomMenuButton unitsButton;
    [SerializeField] private BottomMenuButton crownButton;
    [SerializeField] private List<BottomMenuButton> bottomButtons;
    [SerializeField] private GameObject battleMenuPanel;
    [SerializeField] private GameObject unitsPanel;

    private void Start()
    {
        BattleMenuButtonClicked();
    }

    public void DeactivateAllButtons()
    {
        foreach(BottomMenuButton b in bottomButtons)
        {
            b.ChangeState(false);
        }
    }

    public void BattleMenuButtonClicked()
    {
        DeactivateAllButtons();
        battleMenuButton.ChangeState(true);
        battleMenuPanel.SetActive(true);
        unitsPanel.SetActive(false);
    }

    public void UnitsButtonClicked()
    {
        DeactivateAllButtons();
        unitsButton.ChangeState(true);
        battleMenuPanel.SetActive(false);
        unitsPanel.SetActive(true);
    }

}
