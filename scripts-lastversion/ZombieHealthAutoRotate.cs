using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieHealthAutoRotate : MonoBehaviour
{
    public Transform cameraT;
    // Update is called once per frame
    void Update()
    {
        Vector3 pos = cameraT.position;
        transform.LookAt(pos);
        transform.Rotate(0, 180, 0);
        
    }
}
