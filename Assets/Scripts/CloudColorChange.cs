using System.Collections;
using UnityEngine;

public class CloudColorChange : ProjectileBehaviour
{
    private void Start()
    {
        StartCoroutine(changeColor());
    }

    private IEnumerator changeColor() {
        yield return new WaitForSeconds(7.5f/_flightSpeed);
        if (_cloudType == 0)
        {
            _cloudType = 1;
            GetComponent<MeshRenderer>().material.color = Color.white;
        }
        else {
            _cloudType = 0;
            GetComponent<MeshRenderer>().material.color = Color.black;
        }
    }
}
