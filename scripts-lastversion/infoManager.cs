using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class infoManager : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Text infoText;
    bool autoHide=true;
    float timer = 0;
    int duration;
    // Start is called before the first frame update

    public void setMessage(string m,bool autohide, int d) {
        panel.SetActive( true);
        infoText.text = m;
        timer=Time.time;
        this.duration= d;
        this.autoHide = autohide;
    }
    public void remove()
    {
        panel.SetActive(false);
    }
    public void Update() {
        if (!autoHide) {
            return;
        }
        if (Time.time - timer > duration)
        {
            panel.SetActive(false);
        }
    }

    
}
