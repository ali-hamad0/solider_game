using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUpdate : MonoBehaviour
{
    [SerializeField] Text playerHealthValue;
    [SerializeField] Text healthPackValue;
    [SerializeField] Text magazinesValue;
    [SerializeField] Text grenadesValue;
    [SerializeField] Text killedZombiesValue;
    [SerializeField] Image healthIcon;
    [SerializeField] Sprite[] hearts;
    [SerializeField] Texture bullet;
    [SerializeField] RectTransform bulletsRec;
    // Start is called before the first frame update
    void Start()
    {
        updateBullets();
    }

    // Update is called once per frame
    void Update()
    {
        playerHealthValue.text = ""+GameData.PlayerHealth;
        healthPackValue.text = ""+GameData.healthPack;
        magazinesValue.text = "" + GameData.magazines;
        grenadesValue.text = "" + GameData.grenades;

        int hindex = GameData.PlayerHealth / 20;
        if (hindex < 0) hindex = 0;
        if (hindex > 5) hindex = 5;
        healthIcon.sprite = hearts[hindex];
        
        
        
    }
    public void updateBullets() {
        for (int index = 0; index < bulletsRec.childCount; index++)
        {
            if (index < GameData.bullets) bulletsRec.GetChild(index).gameObject.SetActive(true);
            else bulletsRec.GetChild(index).gameObject.SetActive(false);
        }
    }
    private void OnGUI()
    { /*
        for (int i = 0; i < GameData.bullets; i++)
        {

            float w = bulletsRec.rect.width / 30;
            float h = bulletsRec.rect.height;

            Rect r = new Rect(bulletsRec.rect.x + i * w, bulletsRec.rect.y, w - 1, h);
            Rect r1 = new Rect(700+ i * w, 75,9, 50);
            GUI.DrawTexture(r1, bullet);

        }
        */
    }
}
