using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeExplosion : MonoBehaviour
{
    float startTime;
    public int delay = 4;
    [SerializeField] AudioClip explosionSound;
    AudioSource soundPlayer;
    bool isExploided = false;
    [SerializeField] ParticleSystem explosionEffect;
    // Start is called before the first frame update
    void Start()
    {
        startTime=Time.time;
        soundPlayer = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isExploided) return;
        if (Time.time - startTime >= delay) {
            isExploided = true;
            Instantiate(explosionEffect, transform.position,Quaternion.identity);
            StartCoroutine("exploide");
           
        }
        
    }

    IEnumerator exploide() {

        RaycastHit[] hits = Physics.SphereCastAll(transform.position, 5, Vector3.up);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject.tag == "Zombie")
            {
                Debug.Log("zombie hit");
                ZombieBehaviour b = hit.collider.GetComponentInParent<ZombieBehaviour>();
                if (b != null)
                {
                    float damage = 100 * (1 - (b.transform.position - transform.position).magnitude / 5);

                    b.Damage(40);
                }
            }
            else Debug.Log(" hit");


        }
        soundPlayer.PlayOneShot(explosionSound);

        yield return new WaitForSeconds(2);
        Destroy(gameObject);
                  
    }
}
