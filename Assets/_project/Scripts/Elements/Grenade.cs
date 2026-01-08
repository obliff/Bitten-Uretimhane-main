using System;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    private GameDirector _gameDirector;

    public List<Enemy> enemiesInRange;

    private Player _player;

    public void StartGrenade(GameDirector gameDirector)
    {
        _gameDirector = gameDirector;
    }
    private void OnCollisionEnter(Collision collision)
    {
        Explode();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy") && !enemiesInRange.Contains(other.GetComponent<Enemy>()))
        {
            enemiesInRange.Add(other.GetComponent<Enemy>());
        }
        if (other.CompareTag("Player"))
        {
            _player = other.GetComponent<Player>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy") && enemiesInRange.Contains(other.GetComponent<Enemy>()))
        {
            enemiesInRange.Remove(other.GetComponent<Enemy>());
        }
        if (other.CompareTag("Player"))
        {
            _player = null;
        }
    }

    private void Explode()
    {
        foreach (var e in enemiesInRange)
        {
            e.GetHit(100);
        }
        if (_player != null)
        {
            print("in if");
            _player.GetHit(5);
        }
        _gameDirector.fXManager.PlayGrenadeExlodePS(transform.position);
        Destroy(gameObject);
    }
}
