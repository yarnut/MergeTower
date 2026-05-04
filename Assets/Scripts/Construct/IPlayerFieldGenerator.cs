using System;

public interface IPlayerFieldGenerator
{
    public event Action OnCagesGenerated;

    public void SetUpMap(int level);
}
