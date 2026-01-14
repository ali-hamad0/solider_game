using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameData
{
    public static int PlayerHealth = 100;
    public static int healthPack = 1;
    public static int magazines = 2;
    public static int magazineSize=15;
    public static int bullets = 5;
    public static int grenades = 10;
    public static int killedZombies = 0;
    public enum ShootMode {BURST, NORMAL};
    public static ShootMode shootMode=ShootMode.NORMAL;

    public static void addHealthPack() {
        if (PlayerHealth < 50) PlayerHealth += 50;
        else healthPack++;
    }
    public static void addMagazine()
    {
        if (bullets==0) bullets = 30;
        else magazines++;
    }

    public static void print() {
        Debug.Log("Player Health=" + PlayerHealth +
            " HP=" + healthPack + " Bullets=" + bullets + " Magazines=" + magazines);
    }
    public static void damagePlayer(int d) {
        PlayerHealth -= d;
        if (PlayerHealth < 50 && healthPack>0)
        {
            PlayerHealth+=50;
            healthPack--;
        }
        if (PlayerHealth < 50) {
            GameObject g = GameObject.Find("InfoGroup");
            if (g != null)
            {
                infoManager im = g.GetComponent<infoManager>();
                if (im != null)
                {
                    im.setMessage("Critical health level, search for health pack", true, 3);
                }
            }
        }
        if (PlayerHealth <= 0)
        {
            Debug.Log("Game OVER");
            LevelManager.gameOver();
        }
    }
    public static void killZombie() {
        killedZombies++;
        if (killedZombies > 4) {
            killedZombies = 0;
            LevelManager.nextLevel();
        }
    
    }
    
}
