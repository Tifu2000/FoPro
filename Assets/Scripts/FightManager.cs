using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microlight.MicroBar;

public class FightManager : MonoBehaviour
{
    int _playerHealth;
    [SerializeField] private MicroBar _playerHealthBar;
    [SerializeField] private float _timer;
    private bool _hasBeenHit = false;

    private void Start()
    {
        _playerHealth = 6;
        _playerHealthBar.Initialize(_playerHealth);
        StartCoroutine(fightTimer());
    }

    private IEnumerator fightTimer() {
        yield return new WaitForSecondsRealtime(_timer);
        triggerGameOver();
    }

    public void reducePlayerHealth() {
        if (!_hasBeenHit)
        {
            StartCoroutine(playerGracePeriodAfterGettingHit());
            _playerHealth -= 1;
            _playerHealthBar.UpdateHealthBar(_playerHealth);
            if (_playerHealth <= 0)
            {
                StartCoroutine(triggerGameOver());
            }
        }
    }

    private IEnumerator playerGracePeriodAfterGettingHit() {
        _hasBeenHit = true;
        yield return new WaitForSeconds(0.5f);
        _hasBeenHit = false;
    }

    private IEnumerator triggerGameOver() {
        yield return new WaitForSeconds(3.5f);
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/VerlierSzene").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/VerlierSzene");
        }
    }
}
