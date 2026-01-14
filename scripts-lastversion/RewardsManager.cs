using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardsManager : MonoBehaviour
{
    [SerializeField] GameObject[] rewards;
    int current = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void generateReward(Vector3 pos) {
        GameObject reward = Instantiate(rewards[current++]);
        current%=rewards.Length;
        reward.transform.position = pos+new Vector3(0,1.5f,0);
        reward.transform.parent = transform;
    }
}
