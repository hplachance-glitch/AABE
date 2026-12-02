/**
Manages a collection of enemies within a designated trigger area.
Provides methods for registering enemies as they enter the trigger
and removing them when they leave or are destroyed.
**/
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    // create an empty list of enemies
    public List<Enemy> enemiesInTrigger = new List<Enemy>();

    // registers an enemy into range by adding it to the tracking list
    public void AddEnemy(Enemy enemy)
    {
        enemiesInTrigger.Add(enemy);
    }

    // removes an enemy so it is no longer tracked
    public void RemoveEnemy(Enemy enemy)
    {
        enemiesInTrigger.Remove(enemy);
    }
}
