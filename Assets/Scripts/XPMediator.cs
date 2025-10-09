using UnityEngine;

public class XPMediator
{
    private IBuildingMover _buildingMover;
    private IPlayer _player;

    public XPMediator(IBuildingMover mover, IPlayer player)
    {
        _player = player;
        _buildingMover = mover;
        Start();
    }

    private void Start()
    {
        _buildingMover.OnBuildingMerged += UpdatePlayerXP;
    }

    private void UpdatePlayerXP()
    {
        _player.IncreaseXPBy(5f);
    }
}
