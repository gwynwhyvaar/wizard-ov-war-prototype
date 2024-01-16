using System;

using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    const string YOU_DIED_CANVAS_TAG = "game-over-canvas";
    const string MAIN_MENU_CANVAS_TAG = "main-menu-canvas";
    // Update is called once per frame
    void Update()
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
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
    }
}
