using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBehaviour : MonoBehaviour
{
    private GameObject _player;
    private FightManager _fightManager;
    private Vector3 _lastPlayerPos;
    private int _cloudType;
    private float _lifeTime, _currentTime;

    private void Start()
    {
        _lifeTime = 20f;
        _currentTime = 0f;
        _cloudType = Random.Range(0, 2);
        _player = GameObject.FindGameObjectWithTag("Player");
        _lastPlayerPos = new Vector3(_player.transform.position.x,_player.transform.position.y+1, _player.transform.position.z);
        transform.rotation = Quaternion.LookRotation(_lastPlayerPos);
        if (_cloudType == 0)
        {
            GetComponent<MeshRenderer>().material.color = Color.black;
        }
        else
        {
            GetComponent<MeshRenderer>().material.color = Color.white;
        }
    }
    private void FixedUpdate()
    {
        transform.position += transform.forward * 4f * Time.deltaTime;
        if (_currentTime >= _lifeTime) {
            Destroy(gameObject);
        }
        _currentTime += Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        _fightManager = GameObject.FindObjectOfType<FightManager>();
        if (_cloudType == 0 && collision.gameObject.tag == "BlackHand")
        {
            _fightManager.reducePlayerHealth();
            Destroy(gameObject);
        }
        if (_cloudType == 1 && collision.gameObject.tag == "WhiteHand") 
        {
            _fightManager.reducePlayerHealth();
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Player") {
            _fightManager.reducePlayerHealth();
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Boss") {
            collision.gameObject.GetComponent<BossBehaviour>().reduceHealth();
            Destroy(gameObject);
        }
    }
}
