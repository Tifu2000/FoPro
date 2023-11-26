using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTeleporter : MonoBehaviour
{
    [SerializeField] private Vector3[] _spots;

    public void TeleportPlayer(int spot)
    { 
        transform.position = _spots[spot];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        for (int i = 0; i < _spots.Length; i++)
        {
            Gizmos.DrawSphere(_spots[i], 0.1F);
        }
    }
}
