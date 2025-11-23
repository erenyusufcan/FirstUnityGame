using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<Enemy> enemies; 
    public Enemy enemyPrefab;

    public void RestartEnemyManager()
    {
        DeleteEnemies();
        GenerateEnemies();
    }

    private void GenerateEnemies()
    {
    }

    private void DeleteEnemies()
    {
    }

    public void StopEnemies()
    {
        foreach (var i in enemies)
        {
            i.speed = 0;
        }
    }
}
