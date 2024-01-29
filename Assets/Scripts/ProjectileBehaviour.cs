using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ProjectileBehaviour : MonoBehaviour
{
    protected Transform _player, _boss;
    private FightManager _fightManager;
    private Vector3 _lastPlayerPos;
    protected int _cloudType;
    protected float _lifeTime, _currentTime;
    protected float _flightSpeed;
    protected bool _wasRedirected;

    private void Awake()
    {
        StartCoroutine(turnOnColliderforPlayer());
        _wasRedirected = false;
        _lifeTime = 30f;
        _currentTime = 0f;
        _flightSpeed = Random.Range(5, 11);
        _cloudType = Random.Range(0, 2);
        _player = GameObject.FindGameObjectWithTag("Player")?.transform;
        _boss = GameObject.FindGameObjectWithTag("Boss")?.transform;
        if (_cloudType == 0)
        {
            GetComponent<MeshRenderer>().material.color = Color.black;
        }
        else
        {
            GetComponent<MeshRenderer>().material.color = Color.white;
        }
    }

    private IEnumerator turnOnColliderforPlayer() {
        yield return new WaitForSeconds(0.5f);
        GetComponent<Collider>().enabled = true;
    }
    public virtual void FixedUpdate()
    {
        if (!_wasRedirected)
        {
            transform.position = Vector3.MoveTowards(transform.position, _player.position, _flightSpeed * Time.deltaTime);
        }
        else {
            transform.position = Vector3.MoveTowards(transform.position, _boss.transform.position, _flightSpeed * Time.deltaTime);

        }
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
            Debug.Log("Hit hand");
            Destroy(gameObject);
        }
        if (_cloudType == 1 && collision.gameObject.tag == "BlackHand")
        {
            _wasRedirected = true;
            Debug.Log("Redirected");
        }
        if (_cloudType == 1 && collision.gameObject.tag == "WhiteHand") 
        {
            _fightManager.reducePlayerHealth();
            Debug.Log("Hit hand");

            Destroy(gameObject);
        }
        if (_cloudType == 0 && collision.gameObject.tag == "WhiteHand")
        {
            _wasRedirected = true;
            Debug.Log("Redirected");
        }
        if (collision.gameObject.tag == "Player") {
            _fightManager.reducePlayerHealth();
            Debug.Log("Hit Player");
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Boss" && _wasRedirected) {
            collision.gameObject.GetComponent<BossBehaviour>().reduceHealth();
            Destroy(gameObject);
        }
    }
}
