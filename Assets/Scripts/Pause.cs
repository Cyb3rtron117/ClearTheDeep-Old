using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public InputAction pauseAction;

    public static bool IsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Pause");
    }

    // Update is called once per frame
    void Update()
    {
        if(pauseAction.WasPressedThisFrame())
        {
            if(IsPaused == false)
            {
                print("paused");
                PauseGame();
            }
            else
            {
                print("resume");
                ResumeGame();
            }
        }
        
    }

    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        IsPaused = true;
        Player.GetComponent<Movement>().enabled = false;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;
        Player.GetComponent<Movement>().enabled = true;
    }

    public void HideMenu()
    {
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
    }
}
