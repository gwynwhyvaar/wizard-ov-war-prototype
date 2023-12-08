using System;

using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("In enter event");
            try
            {
                SceneManager.LoadScene("Level_One");
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
    }
}
