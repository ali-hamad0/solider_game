using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    bool isPaused = false;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            PauseResume();
        }
    }

    public void PauseResume()
    {
        isPaused = !isPaused;
        Time.timeScale = (isPaused?0:1);
        GameObject g= GameObject.Find("InfoGroup");
        if (g != null) { 
            infoManager im=g.GetComponent<infoManager>();
            if (im != null) {
                if (isPaused)
                    im.setMessage("PAUSED click ESC to RESUME", false, 10);
                else im.remove();
            }
        }
        
    }
}
