using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class grenadeIndicator : MonoBehaviour
{
    [SerializeField] Texture bar;
    [SerializeField] Texture background;
    [SerializeField] Rect rectPosition;
    Vector2 pos;
    float height, width;
    bool up = true;
    private float value = 0;
    float startTime = 0;
    // Start is called before the first frame update
    void Start()
    {
        pos = new Vector2(rectPosition.x, Screen.height-rectPosition.y);
        height = rectPosition.height;
        width = rectPosition.width;
             
    }

    // Update is called once per frame
    void Update()
    {
        if(up)
            value = value + (Time.deltaTime) * 90 / 4;
        else value = value - (Time.deltaTime) * 90 / 4;
        if (value > 90) up = false;
        if(value < 0) up=true;
    }
    private void OnEnable()
    {
        up = true;
        value = 0;

    }
    private void OnGUI()
    {
        GUI.DrawTexture(new Rect(pos.x,pos.y-height,width,height),background);
        int numbars = Value / 10;
        int h = (int)(height / 10);
        for (int i = 1; i <= numbars; i++) {
            GUI.DrawTexture(new Rect(pos.x+2,pos.y-i*h,width-4,h-2),bar);
        }

    }
    public int Value {
        get { return (int)value + 10; } 
    }
}
