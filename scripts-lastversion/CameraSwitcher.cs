using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] Camera[] cameras;
    int current = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) { 
            current = (current + 1)%cameras.Length;
            for(int i=0; i<cameras.Length;i++) {
                cameras[i].enabled = (i == current);
            }
            
        }
        
    }
}
