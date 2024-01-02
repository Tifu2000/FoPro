using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightManager : MonoBehaviour
{
    int _playerHealth;

    private void Start()
    {
        _playerHealth = 5;
    }

    public void reducePlayerHealth() {
        _playerHealth -= 1;
        if (_playerHealth <= 0) {
            triggerGameOver();
        }
    }

    private void triggerGameOver() {
        Debug.Log("Game Over");
    }
}
