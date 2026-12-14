using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{

    public void PlayGame(string gameSceneName)
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings(string settingsSceneName)
    {
        SceneManager.LoadScene(settingsSceneName);
    }

    public void ReturnToMainMenu(string menuSceneName)
    {
        SceneManager.LoadScene(menuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Game is quitting...");
        Application.Quit(); 
    }
}
