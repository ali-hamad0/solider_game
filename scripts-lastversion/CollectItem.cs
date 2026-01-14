using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectItem : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") {
            if (gameObject.tag == "HealthPack")
                GameData.addHealthPack();
            if (gameObject.tag == "Magazine")
                GameData.addMagazine();
            if (gameObject.tag == "Grenade")
                GameData.grenades++;
            Destroy(gameObject);
        }
        GameData.print();
    }
}
