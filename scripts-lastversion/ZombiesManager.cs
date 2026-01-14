using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombiesManager : MonoBehaviour
{
    [SerializeField] Transform cameraT;
    [SerializeField] Transform playerT;
    public int maxZombies = 20, minZombies = 10;
    public int currentCount = 0;
    float lastAdded = 0;
    [SerializeField] GameObject zPrefab;
    [SerializeField] int AddInterval = 10;
    // Start is called before the first frame update
    void Start()
    {
        while (currentCount < minZombies) addZombie();        
    }

    private void addZombie() {
        Vector3 position = new Vector3(Random.Range(-40,40), 0, Random.Range(-40, 40));
        GameObject zt =Instantiate(zPrefab);
       
        ZombieHealthAutoRotate zh= zt.GetComponentInChildren<ZombieHealthAutoRotate>();
        zh.cameraT = cameraT;

        ZombieBehaviour behaviour = zt.GetComponent<ZombieBehaviour>();
        behaviour.setPlayerTransform(playerT);
        zt.transform.position = position;
        zt.transform.parent = transform;
        currentCount++;
        lastAdded = Time.time;
        
    }
    // Update is called once per frame
    void Update()
    {
        while (currentCount < minZombies) addZombie();
        if (currentCount < maxZombies)
        {
            if (Time.time - lastAdded > AddInterval) { 
                addZombie();
            }
        
        }

    }
    public void UpdateTargets() {
        foreach (Transform t in transform) {
            t.GetComponent<ZombieBehaviour>().setTarget(playerT.position);
        }
    }
}
