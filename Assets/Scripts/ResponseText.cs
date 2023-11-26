using Meta.WitAi;
using Meta.WitAi.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResponseText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeText(WitResponseNode Node)
    {
        GetComponent<TMPro.TextMeshPro>().text = Node.GetIntentName();
    }
}
