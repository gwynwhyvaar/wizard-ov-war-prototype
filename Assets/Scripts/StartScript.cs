using System;

using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    const string YOU_DIED_CANVAS_TAG = "game-over-canvas";
    const string MAIN_MENU_CANVAS_TAG = "main-menu-canvas";
    const string END_GAME_MENU_TAG = "end-menu-canvas";
    // Update is called once per frame
    void Update()
    {
        GoToMenuOrLevelOne();
        QuitGame();
    }
    void GoToMenuOrLevelOne()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            try
            {
                // go back to the level one ..
                if (gameObject.tag.Equals(MAIN_MENU_CANVAS_TAG))
                {
                    SceneManager.LoadScene("ArenaLevel_01");
                }
                // go back to the main menu ..
                if (gameObject.tag.Equals(YOU_DIED_CANVAS_TAG))
                {
                    SceneManager.LoadScene("TitleScene");
                }
                if (gameObject.tag.Equals(END_GAME_MENU_TAG))
                {
                    SceneManager.LoadScene("TitleScene");
                }
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
    }
    void QuitGame()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
            Application.Quit();
        }
    }
}
