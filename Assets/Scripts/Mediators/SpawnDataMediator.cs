using UnityEngine;
using System;
public class SpawnDataMediator
{
    private ISpawnController _spawnController;
    private IGameDataController _dataController;

    public SpawnDataMediator(ISpawnController spawnController, IGameDataController dataController)
    {
        _spawnController = spawnController;
        _dataController = dataController;
        Start();
    }

    private void Start()
    {
        _spawnController.onBattleScreenBecome += TransferData;

    }

    private void TransferData()
    {
        _spawnController.SetParams(_dataController.GetUnitsParams());
    }
}
