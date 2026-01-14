using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieBehaviour : MonoBehaviour
{
    Animator animator;
    Transform PlayerTransform;
    int health = 100;
    NavMeshAgent agent;
    bool isDead = false,isIDLE=true,isRunning=false,isWalking=false,isAttaking=false ;
    float lastAttack = 0;
    // Start is called before the first frame update
    void Start()
    {   
        animator=GetComponentInChildren<Animator>();
        if (animator == null)
            Debug.Log("Animator null");
        agent = GetComponent<NavMeshAgent>();
        if (agent == null) Debug.Log("Agent not got");
    }
    public void setTarget(Vector3 pos)
    {
        //agent = GetComponent<NavMeshAgent>();
        if (agent == null || !agent.enabled) return;
        agent.SetDestination( pos);
    }
    // Update is called once per frame
    void Update()
    {
        if (isDead) return;
        agent.speed=health/100f;
        float d = Vector3.Distance(transform.position, PlayerTransform.position);
        if (d<1.5f)
        {
            isAttaking = true;
            isRunning = false;
            isIDLE = false;
            isWalking = false;
            if (Time.time - lastAttack > 1)
            {
                lastAttack = Time.time;
                GameData.damagePlayer(1);
            }
            
           
        }
        else if (d < 5)
        {
            isAttaking = false;
            isRunning =true;
            isWalking = false;
            isIDLE=false;
        }
        else {
            isAttaking = false;
            isWalking =true;
            isRunning=false;
            isIDLE = false; 

        }
        updateAnimator();

    }
    public void Damage(int damage) { 
        if(isDead) return;
        health-=damage;
        Debug.Log("Health=" + health);
        GetComponentInChildren<TextMesh>().text=health.ToString();
        if (health <= 0)
        {
            isDead = true;
            updateAnimator();
            StartCoroutine(die());
        }
           
    }
    IEnumerator die() {
        GameData.killZombie();
        FindObjectOfType<RewardsManager>().generateReward(transform.position);
        Debug.Log("Killed Zombie");
        agent.enabled=false;
        yield return new WaitForSeconds(3);
        Destroy(gameObject);
    }
    public void setPlayerTransform(Transform p) {
        PlayerTransform = p;    
    }
    public void updateAnimator()
    {
        animator.SetBool("isAttacking", isAttaking);
        animator.SetBool("isWalking", isWalking);
        animator.SetBool("isRunning", isRunning);
        if(isDead && isRunning) 
            animator.SetBool("isFallingF", true);
        else animator.SetBool("isFallingB", isDead);
    }
}
