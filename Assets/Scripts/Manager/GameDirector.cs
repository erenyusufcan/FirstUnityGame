using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public EnemyManager EnemyManager;
    public LevelManager LevelManager;

    private void Start()
    {
        LevelManager.RestartLevel();
    }
    public void LevelCompleted()
    {
        EnemyManager.StopEnemies();
    }
    public void LevelFailed()
    {
        EnemyManager.StopEnemies();
    }

    
}
