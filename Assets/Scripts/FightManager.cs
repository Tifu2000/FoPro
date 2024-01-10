using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microlight.MicroBar;

public class FightManager : MonoBehaviour
{
    int _playerHealth;
    [SerializeField] private MicroBar _playerHealthBar;
    [SerializeField] private float _timer;

    private void Start()
    {
        _playerHealth = 5;
        _playerHealthBar.Initialize(_playerHealth);
        StartCoroutine(fightTimer());
    }

    private IEnumerator fightTimer() {
        yield return new WaitForSecondsRealtime(_timer);
        triggerGameOver();
    }

    public void reducePlayerHealth() {
        _playerHealth -= 1;
        _playerHealthBar.UpdateHealthBar(_playerHealth);
        if (_playerHealth <= 0) {
            triggerGameOver();
        }
    }

    private void triggerGameOver() {
        if (!UnityEngine.SceneManagement.SceneManager.GetSceneByName("Scenes/Game Over").isLoaded)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Game Over");
        }
    }
}
