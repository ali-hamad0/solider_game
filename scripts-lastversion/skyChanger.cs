using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skyChanger : MonoBehaviour
{
    [SerializeField] int SecondsChangeInterval = 60;
    [SerializeField] Material[] skies;
    int current = 0;
    float lastChange = 0;
    // Start is called before the first frame update
    void Start()
    {
        lastChange = Time.time;   
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time - lastChange > SecondsChangeInterval)
        {
            current++;
            current %= skies.Length;
            RenderSettings.skybox = skies[current];
            //Debug.Log("sky change");
            lastChange = Time.time;
        }
            
        
    }
}
