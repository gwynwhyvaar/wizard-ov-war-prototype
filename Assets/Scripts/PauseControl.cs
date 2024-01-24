using TMPro;

using UnityEngine;

public class PauseControl : MonoBehaviour
{
    public static bool IsGamePaused { get; set; }
    [SerializeField] TextMeshProUGUI _pauseText;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            IsGamePaused = !IsGamePaused;
            PauseGame();
        }
        if (Input.GetKeyUp(KeyCode.Q) && IsGamePaused)
        {
            QuitGame();
        }
    }
    void PauseGame()
    {
        if (IsGamePaused)
        {
            // set the text to 'PAUSED'
            if (_pauseText != null)
            {
                _pauseText.text = "Game PAUSED\n\n[ESCAPE] to return back to game.\n[Q] to Quit game.";
            }
            Time.timeScale = 0f;
        }
        else
        {
            _pauseText.text = string.Empty;
            Time.timeScale = 1f;
        }
    }
    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
