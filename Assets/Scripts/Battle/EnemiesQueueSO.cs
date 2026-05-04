using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EnemiesQueueScriptableObject", menuName = "ScriptableObjects/EnemiesQueueScriptableObject")]
[System.Serializable]
public class EnemiesQueueSO : ScriptableObject
{
    [SerializeField] private LevelsEQ levelsEQ;

    public void SetParameters(List<List<Dictionary<string, int>>> levels)
    {
        levelsEQ = new LevelsEQ();
        foreach (List<Dictionary<string, int>> level in levels)
        {
            LevelEQ waves = new LevelEQ();
            foreach (Dictionary<string, int> enemie in level)
            {
                WaveEQ enemiesQ = new WaveEQ();
                int i = 0;
                enemiesQ.EnemiesQ.SerDictItems = new SerDictItem[enemie.Keys.Count];
                foreach (string enemieName in enemie.Keys)
                {
                    enemiesQ.EnemiesQ.SerDictItems[i] = new SerDictItem();
                    enemiesQ.EnemiesQ.SerDictItems[i].name = enemieName;
                    enemiesQ.EnemiesQ.SerDictItems[i].value = enemie[enemieName];
                    i++;
                }
                waves.Waves.Add(enemiesQ);
            }
            levelsEQ.Levels.Add(waves);
        }
    }

    public Dictionary<string, int> GetWave(int levelNum, int waveNum)
    {
        LevelEQ levEQ = levelsEQ.Levels[levelNum];
        WaveEQ waveEQ = levEQ.Waves[waveNum];
        Dictionary<string, int> enemies = new Dictionary<string, int>();
        foreach (SerDictItem item in waveEQ.EnemiesQ.SerDictItems)
        {
            enemies.Add(item.name, item.value);    
        }
        return enemies;
    }

    public int GetWavesNumberForLevel(int lev)
    {
        LevelEQ levEQ = levelsEQ.Levels[lev];
        return levEQ.Waves.Count;
    }
}
