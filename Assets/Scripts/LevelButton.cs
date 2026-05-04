using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private Text levelText;
    [SerializeField] private int level;
    private IPlayer _player;
    public event Action<int> buttonClicked;


    [Inject]

    private void Construct(IPlayer player)
    {
        _player = player;
    }

    private void Start()
    {
        SetUpButton();
        if (level == _player.GetLevel())
        {
            ButtonClicked();
        }
    }

    public void SetLevel(int lev)
    {
        level = lev;
    }

    public int GetLevel() => level;

    public void SetUpButton()
    {
        levelText.text = level.ToString();
        if(_player.GetLevel() < level)
        {
            GetComponent<Button>().interactable = false;
        }
    }

    public void ButtonClicked()
    {
        _player.SetChoosedLevel(level);
        buttonClicked.Invoke(level);
    }
}
