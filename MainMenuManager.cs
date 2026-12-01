using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public PlayerMovement pm;

    [Header("Scene Routing Settings")]
    [Tooltip("Type the exact name of your main gameplay puzzle level scene here (Case-sensitive!).")]
    [SerializeField] private string gameplaySceneName = "Tutorial";

    public void LoadTutorialScene()
    {
        Time.timeScale = 1f;
        print("Starting Game... Loading layout level scene: " + gameplaySceneName);

        SceneManager.LoadScene(gameplaySceneName, LoadSceneMode.Single);
    }
    public void LoadLevelSelect()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(1);
    }
    public void LoadLevel_1()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(3);
    }
    public void LoadLevel_2()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(4);
    }
    public void LoadLevel_3()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(5);
    }
    public void LoadLevel_4()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(6);
    }
    public void LoadLevel_5()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(7);
    }
    public void LoadLevel_6()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(8);
    }
    public void LoadLevel_7()
    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(9);
    }

    public void LoadMainMenuScene()
    {
        Time.timeScale = 1f;
        print("Exiting to Main Menu...");
        SceneManager.LoadScene("MainMenu");
    }

    public void Unpause()
    {
        print("Resuming...");
        pm.pauseMenu.SetActive(false);
        pm.isPaused = false;
        Time.timeScale = 1f;
    }

    public void QuitGameApplication()
    {
        print("Quit Button Pressed! Closing the application...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}