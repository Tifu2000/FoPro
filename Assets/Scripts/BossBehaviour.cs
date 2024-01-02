using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBehaviour : MonoBehaviour
{
    private bool _isAlive;
    [SerializeField] private int _bossHealth;
    private float _altitude, _currentProjectileTimer;
    [SerializeField] float _maxProjectileTimer;
    [SerializeField] GameObject _projectile;
    private void Start()
    {
        _isAlive = true;
        _altitude = 8f;
        _currentProjectileTimer = 0f;
    }
    private void FixedUpdate()
    {
        if (_isAlive)
        {
            movement();
            if (_currentProjectileTimer >= _maxProjectileTimer)
            {
                spawnProjectile();
                _currentProjectileTimer = 0f;
            }
            _currentProjectileTimer += Time.fixedDeltaTime;
        }
    }

    private void movement() {
        transform.position = new Vector3(_altitude * Mathf.Cos(Time.time), 0, 0);
    }

    private void spawnProjectile() {
        Instantiate(_projectile, transform.position, Quaternion.identity);
    }

    public void reduceHealth() {
        _bossHealth -= 1;
        if (_bossHealth <= 0) {
            _isAlive = !_isAlive;
            playerWin();
        }
    }
    private void playerWin() { 
        //Player has won
    }
}
