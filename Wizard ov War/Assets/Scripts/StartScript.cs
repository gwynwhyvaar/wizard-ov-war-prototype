using System;

using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("In enter event");
            try
            {
                SceneManager.LoadScene("ArenaLevel");
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
    }
}
