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
    void Start()
    {

        _fieldGenerator.CagesGenerated += updateCagesList;

    }

    private void updateCagesList()
    {
        _field.OnCagesCreated();

    }

}
