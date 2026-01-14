using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPMove : MonoBehaviour
{
    CharacterController controller;
    Animator animator;
    
    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        animator = GetComponentInChildren<Animator>();
               
        
    }

    // Update is called once per frame
    void Update()
    {   
        
        float dx = Input.GetAxis("Horizontal");
        float dz = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(dx, 0, dz) * GamePreferences.PlayerSpeed * Time.deltaTime;
        if (dx != 0 || dz != 0)
        {
            transform.Translate(move);
            SetMovingAnimator(true);

            ZombiesManager zm = FindObjectOfType<ZombiesManager>();
            zm.UpdateTargets();
        }
        else {
            SetMovingAnimator(false);
        }
        if (Input.GetAxis("Jump") > 0) {
            Rigidbody rb = GetComponentInChildren<Rigidbody>();
            if (rb != null) rb.AddForce(0, 0.2f, 0, ForceMode.Impulse);
            else Debug.Log("no rigidboday");
        }
    }

    public void SetMovingAnimator(bool moving)
    {
        animator.SetBool("isIdle", !moving);
        animator.SetBool("isRunning", moving);
        animator.SetBool("isDead", false);
        animator.SetBool("isShooting", false);

    }
}
