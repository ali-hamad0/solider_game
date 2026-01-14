using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class autoDestroySelf : MonoBehaviour
{
    [SerializeField] float lifeTime = 1;
    float startLife = 0;
    void Start()
    {
        startLife = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time -startLife> lifeTime) Destroy(gameObject);
    }
}
