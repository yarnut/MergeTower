using UnityEngine;

public class XPMediator
{
    private IBuildingMover _buildingMover;
    private IPlayer _player;
    private IObstaclesController _obstaclesController;

    public XPMediator(IBuildingMover mover, IPlayer player, IObstaclesController obstaclesController)
    {
        _player = player;
        _buildingMover = mover;
        _obstaclesController = obstaclesController;
        Start();
    }

    private void Start()
    {
        _buildingMover.OnBuildingMerged += UpdatePlayerXP;
        _obstaclesController.OnSwitchToConstruct += SetAmountsToObstacleController;
        _obstaclesController.OnSoftSpent += ChangeSoftAmount;
        _obstaclesController.OnHardSpent += ChangeHardAmount;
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
}
