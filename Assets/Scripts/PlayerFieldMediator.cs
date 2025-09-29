using UnityEngine;

public class PlayerFieldMediator
{
    private IPlayerFieldGenerator _fieldGenerator;
    private IPlayerField _field;

    public PlayerFieldMediator(IPlayerFieldGenerator playerFieldGenerator, IPlayerField field)
    {
        _fieldGenerator = playerFieldGenerator;
        _field = field;
        Start();
    }

    private void Start()
    {
        _fieldGenerator.OnCagesGenerated += UpdateCagesList;
    }

    private void UpdateCagesList()
    {
        _field.OnCagesCreated();
    }
}
