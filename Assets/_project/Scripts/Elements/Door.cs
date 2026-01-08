using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform leftWingPivot;
    public Transform rightWingPivot;
    private bool _isPlayerInRange;
    private bool _isDoorOpen;
    public List<Enemy> enemies;
    public void StartDoor(List<Enemy> e)
    {
        enemies = e;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInRange = true;
        }
    }
    public void EnemyDied(Enemy enemy)
    {
        enemies.Remove(enemy);
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInRange = false;
            if (_isDoorOpen)
            {
                CloseDoor();
            }
        }
    }
    private void Update()
    {
        if (_isPlayerInRange && Input.GetKeyDown(KeyCode.E) && !_isDoorOpen && enemies.Count == 0)
        {
            OpenDoor();
        }
        else if (_isPlayerInRange && Input.GetKeyDown(KeyCode.E) && _isDoorOpen)
        {
            CloseDoor();
        }
    }
    public void OpenDoor()
    {
        leftWingPivot.DOKill();
        rightWingPivot.DOKill();
        leftWingPivot.DOLocalMoveZ(.5f, 1f);
        rightWingPivot.DOLocalMoveZ(-2.3f, 1f);
        _isDoorOpen = true;
    }
    public void CloseDoor()
    {
        leftWingPivot.DOKill();
        rightWingPivot.DOKill();
        leftWingPivot.DOLocalMoveZ(-.88f, 1f);
        rightWingPivot.DOLocalMoveZ(-.88f, 1f);
        _isDoorOpen = false;
    }    
}
