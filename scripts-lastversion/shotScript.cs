using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shotScript : MonoBehaviour
{
    [SerializeField] Texture targetIcon;
    [SerializeField] GameObject grenade;
    [SerializeField] AudioClip shootSound;
    [SerializeField] AudioClip emptyShootSound;
    [SerializeField] AudioClip bulletOnGround;
    [SerializeField] AudioClip loadingSound;
    [SerializeField] ParticleSystem gunEffect;
   
    // Start is called before the first frame update
    Camera mainCam;
    bool canShoot=true;
    float lastShoot = 0;
    AudioSource audioPlayer;
    Animator animator;
    [SerializeField] GameObject grenadeIndicatorGO;
    void Start()
    {
        mainCam =Camera.main;
        audioPlayer = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.B))
        {
            if (GameData.shootMode == GameData.ShootMode.BURST)
            {
                GameData.shootMode = GameData.ShootMode.NORMAL;
            }
            else GameData.shootMode = GameData.ShootMode.BURST;
        }
        if (Input.GetMouseButtonDown(1)) {
            if (GameData.grenades == 0) return;
            //prepare a grenade to throw
            //active the indicator
            grenadeIndicatorGO.SetActive(true);
            grenadeIndicatorGO.GetComponent<grenadeIndicator>().enabled = true;
        }
        if (Input.GetMouseButtonUp(1))
        {
            //throw the grenade
            if (GameData.grenades == 0) return;
            GameData.grenades--;
            int indicatorValue = grenadeIndicatorGO.GetComponent<grenadeIndicator>().Value;
            grenadeIndicatorGO.GetComponent<grenadeIndicator>().enabled = false;
            grenadeIndicatorGO.SetActive(false);
            GameObject g = Instantiate(grenade);
            g.transform.position = transform.position + new Vector3(1, 2, 1.5f);
            Vector3 force = 5 * transform.forward + 1* transform.right + 5 * transform.up;
            force = force * indicatorValue/50f;
            g.GetComponent<Rigidbody>().AddForce(force, ForceMode.Impulse);
            g.GetComponent<AudioSource>().PlayOneShot(bulletOnGround);
        }

        if (Time.time - lastShoot > 0.5) canShoot = true;
        
        if (!canShoot) return;

        if (Input.GetAxis("Fire1") > 0)
        {
            lastShoot = Time.time;
            canShoot = false;
            int nbOfshots = GameData.shootMode == GameData.ShootMode.BURST ? 5 : 1;
            StartCoroutine(shoot(nbOfshots));
        }
            
        
    }
    IEnumerator shoot(int nb) {
        SetShootingAnimator(true);
        
        for (int i = 1; i <= nb; i++)
        {   
            gunEffect.Play();
            if (GameData.bullets > 0)
            {
                GameData.bullets--;
                audioPlayer.PlayOneShot(shootSound);
                audioPlayer.PlayOneShot(bulletOnGround);
                FindObjectOfType<InventoryUpdate>().updateBullets();
            }
            else
            {
                if (GameData.magazines > 0)
                {
                    GameData.magazines--;
                    GameData.bullets = GameData.magazineSize;
                    audioPlayer.PlayOneShot(loadingSound);
                    FindObjectOfType<InventoryUpdate>().updateBullets();
                    break;
                }
                else
                {
                    audioPlayer.PlayOneShot(emptyShootSound);
                    break;
                }
            }

            Ray ray = mainCam.ScreenPointToRay(new Vector3(mainCam.pixelWidth / 2, mainCam.pixelHeight / 2, 0));
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {

                if (hit.collider.gameObject.tag == "Zombie")
                {
                    Debug.Log("zombie hit");
                    ZombieBehaviour b = hit.collider.GetComponentInParent<ZombieBehaviour>();
                    if (b != null) { b.Damage(40); }
                }
                else Debug.Log(" hit");
            }
            
            yield return new WaitForSeconds(0.5f);

        }
       // SetShootingAnimator(false);
    }
    private void OnGUI()
    {
        
        int w = mainCam.pixelWidth, h= mainCam.pixelHeight;
        int targetSize = 20;

        Rect pos = new Rect(w / 2 - targetSize / 2, h / 2 - targetSize / 2, targetSize, targetSize);
        GUI.DrawTexture(pos, targetIcon);
    }

    public void SetShootingAnimator(bool shooting)
    {
        animator.SetBool("isIdle", !shooting);
        animator.SetBool("isRunning", false);
        animator.SetBool("isDead", false);
        animator.SetBool("isShooting",shooting);

    }
}
