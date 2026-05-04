using UnityEngine;

public class XPMediator
{
    private IBuildingMover _buildingMover;
    private IPlayer _player;
    private IObstaclesController _obstaclesController;
    private IPlayerFieldGenerator _fieldGenerator;
    private IBattleController _battleController;

    public XPMediator(IBuildingMover mover, IPlayer player, IObstaclesController obstaclesController, IPlayerFieldGenerator fieldGenerator, IBattleController battleController)
    {
        _player = player;
        _buildingMover = mover;
        _obstaclesController = obstaclesController;
        _fieldGenerator = fieldGenerator;
        _battleController = battleController;
        Start();
    }

    private void Start()
    {
        _buildingMover.OnBuildingMerged += UpdatePlayerXP;
        _obstaclesController.OnSwitchToConstruct += SetAmountsToObstacleController;
        _obstaclesController.OnSoftSpent += ChangeSoftAmount;
        _obstaclesController.OnHardSpent += ChangeHardAmount;
        _fieldGenerator.OnCagesGenerated += SetUpMap;
    }

    private void UpdatePlayerXP()
    {
        _player.IncreaseXPBy(5f);
    }

    private void ChangeSoftAmount(float delta)
    {
        _player.ChangeGoldAmount(delta);
    }

    private void ChangeHardAmount(float delta)
    {
        _player.ChangeGemsAmount(delta);
    }

    private void SetAmountsToObstacleController()
    {
        Debug.Log("controller = " + _obstaclesController);
        _obstaclesController.SetHardAmount(_player.GetGemsAmount());
        _obstaclesController.SetSoftAmount(_player.GetGoldAmount());
    }

    private void SetUpMap()
    {
        _fieldGenerator.SetUpMap(_player.GetChoosedLevel());
        _battleController.SetLevel(_player.GetChoosedLevel());
    }
}
