using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ZigZagMovement : ProjectileBehaviour
{
    private float pingPong;
     public override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!_wasRedirected)
        {
            if (transform.position.x <= 70)
            {
                pingPong = Mathf.PingPong(Time.time*2, 1);
            }
            else if (transform.position.x >= 70)
            {
                pingPong = -Mathf.PingPong(Time.time*2, 1);
            }
            transform.localPosition = new Vector3(pingPong, transform.position.y, transform.position.z);
        }
        else
        {
            transform.localPosition = Vector3.MoveTowards(transform.position, _boss.transform.position, _flightSpeed * Time.deltaTime);

        }
        if (_currentTime >= _lifeTime)
        {
            Destroy(gameObject);
        }
        _currentTime += Time.deltaTime;
    }
}
