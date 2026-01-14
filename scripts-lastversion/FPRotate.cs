using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPRotate : MonoBehaviour
{
    float clampAngle = 30, currentAngle=0;
    [SerializeField] Transform FPCamera;
    [SerializeField] Transform playerTransform;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float ry = Input.GetAxis("Mouse X")*GamePreferences.MouseSensitivity*Time.deltaTime;
        float rx = Input.GetAxis("Mouse Y") * GamePreferences.MouseSensitivity * Time.deltaTime;
        if (ry != 0)
        {
            transform.Rotate(playerTransform.up,ry);
        } 
        if (rx != 0)
        {
            currentAngle += rx;
            if (currentAngle > clampAngle) currentAngle = clampAngle;
            if(currentAngle < -clampAngle) currentAngle = -clampAngle;
            Vector3 rotation = FPCamera.rotation.eulerAngles;
            FPCamera.eulerAngles = new Vector3(currentAngle,rotation.y,rotation.z);
        }
    }
}
