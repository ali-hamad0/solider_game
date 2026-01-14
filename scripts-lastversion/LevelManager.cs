using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelManager : MonoBehaviour
{
    public static int level=0;
    static string[] levels = { "homePage", "level1","level2" };
    public static Texture2D cursor;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void startGame() {
        SceneManager.LoadScene(levels[1]);
        SceneManager.UnloadSceneAsync(levels[0]);
        level = 1;

    }
    public static void gameOver() {
        SceneManager.LoadScene("EndGame");
        SceneManager.UnloadSceneAsync(levels[level]);
    }
    public static void nextLevel() { 
        level++;
        if (level == levels.Length) { 
            level = 0;
            loadHomePage();
        }
        else
        {
            SceneManager.LoadScene(levels[level]);
            SceneManager.UnloadSceneAsync(levels[level-1]);

        }
        

    }
    public static void loadHomePage() {
        Cursor.lockState = CursorLockMode.None;
        Cursor.SetCursor(cursor, new Vector2(0, 0), CursorMode.Auto);
        SceneManager.LoadScene(levels[0]);
    }
}
