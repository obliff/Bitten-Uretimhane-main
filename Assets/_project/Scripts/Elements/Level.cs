using System.Linq;
using UnityEngine;

public class Level : MonoBehaviour
{
    private GameDirector _gameDirector;

    public float levelTime;

    public Door door;


    public void StartLevel(GameDirector gameDirector)
    {        
        _gameDirector = gameDirector;
        foreach (var e in GetComponentsInChildren<Enemy>())
        {
            e.StartEnemy(_gameDirector);
        }
        door.StartDoor(GetComponentsInChildren<Enemy>().ToList());
    }

    public void EnemyDied(Enemy enemy)
    {
        door.EnemyDied(enemy);
    }
}
