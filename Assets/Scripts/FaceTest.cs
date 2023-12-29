using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceTest : MonoBehaviour
{

    [SerializeField] SkinnedMeshRenderer _playerFace;

    public int playerExpression() {
        if (_playerFace.GetBlendShapeWeight(10) >= 20 && _playerFace.GetBlendShapeWeight(11) >= 20)
        {
            Debug.Log("Sad face");
            return 1;
        }

        else if (_playerFace.GetBlendShapeWeight(13) >= 25 && _playerFace.GetBlendShapeWeight(14) >= 25)
        {
            Debug.Log("happy face");
            return 2;
        }

        else
        {
            Debug.Log("Neutral face");
            return 3;
        }
    }

}
