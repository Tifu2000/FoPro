using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microlight.MicroBar;

public class BossBehaviour : MonoBehaviour
{
    private bool _isAlive;
    private float _playerDamage;
    [SerializeField] private float _bossHealth;
    [SerializeField] private MicroBar _bossHealthBar;
    private float _altitude, _currentProjectileTimer;
    [SerializeField] float _maxProjectileTimer;
    [SerializeField] GameObject[] _projectiles;
    private Animator _batAnimator;
    [SerializeField] AudioClip _spitting;
    private void Start()
    {
        _batAnimator = GetComponent<Animator>();
        _isAlive = true;
        _bossHealthBar.Initialize(_bossHealth);
        _playerDamage = 30 + (PlayerStats._currentTrust / 10);
        Debug.Log(_playerDamage);
        _altitude = 8f;
        _currentProjectileTimer = 0f;
    }

    private void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            reduceHealth();
        }
    }
    private void FixedUpdate()
    {
        if (_isAlive)
        {
            movement();
            if (_currentProjectileTimer >= _maxProjectileTimer)
            {
                StartCoroutine(doAttack());
                _currentProjectileTimer = -1f;
            }
            _currentProjectileTimer += Time.fixedDeltaTime;
        }

    }

    private IEnumerator doAttack() {
        _batAnimator.SetTrigger("attack");
        yield return new WaitForSecondsRealtime(1);
        spawnProjectile();
        _batAnimator.ResetTrigger("attack");
    }

    private void movement() {
        transform.position = new Vector3(_altitude * Mathf.Cos(Time.time), transform.position.y, transform.position.z);
    }

    private void spawnProjectile() {
        Instantiate(_projectiles[Random.Range(0,_projectiles.Length)], transform.position, Quaternion.identity);
        GetComponent<AudioSource>().clip = _spitting;
        GetComponent<AudioSource>().Play();
    }

    public void reduceHealth() {
        _batAnimator.SetTrigger("hit");
        _bossHealth -= _playerDamage;
        _bossHealthBar.UpdateHealthBar(_bossHealth);
        if (_bossHealth <= 0) {
            StartCoroutine(playerWin());
        }
    }
    private IEnumerator playerWin() {
        _isAlive = false;
        _batAnimator.ResetTrigger("hit");
        yield return new WaitForSecondsRealtime(1);
        _batAnimator.SetTrigger("dies");
        yield return new WaitForSeconds(3.5f);
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/GewinnSzene").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/GewinnSzene");
        }
    }
}
