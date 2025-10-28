using UnityEngine;

public class PlayerFieldMediator
{
    private IPlayerFieldGenerator _fieldGenerator;
    private IPlayerField _field;
    private IBattleController _battleController;

    public PlayerFieldMediator(IPlayerFieldGenerator playerFieldGenerator, IPlayerField field, IBattleController battleController)
    {
        _fieldGenerator = playerFieldGenerator;
        _field = field;
        _battleController = battleController;
        Start();
    }

    private void Start()
    {
        _fieldGenerator.OnCagesGenerated += UpdateCagesList;
        _battleController.onBattleStart += SetPlayerFieldTransform;
    }

    public void SetPlayerFieldTransform()
    {
        _battleController.SetFieldTransform(_field.GetTransform());
    }

    private void UpdateCagesList()
    {
        _field.OnCagesCreated();
    }
}
