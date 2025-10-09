using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class BattleScreenUIMediator
{
    private IBattleScreenUI _screenUI;
    private IPlayer _player;

    public BattleScreenUIMediator(IBattleScreenUI ui, IPlayer player)
    {
        _player = player;
        _screenUI = ui;
        Start();
    }

    private void Start()
    {
        _player.OnXPChanged += UpdateXPBar;
    }

    private void UpdateXPBar(float xp, float nextLevXP)
    {
        Debug.Log("xp/nextXP" + xp + "/" + nextLevXP);
        _screenUI.moveXpBar(xp, nextLevXP);
    }
}
