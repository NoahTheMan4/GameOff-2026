using UnityEngine;

public class PauseMenuManager : MonoBehaviour
{
    public PlayerMovement pm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void resume()
    {
        pm.pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        pm.isPaused = false;
    }
}