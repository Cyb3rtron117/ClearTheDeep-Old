using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour //its easy enough to know whats going on. It loads a scene with a particular name
{

    public Animator transition;

    public float transitionTime = 1f;
    public void loadMainMenu() //start scene
    {        
        StartCoroutine(LoadNextLevel(0));
    }

    public void loadTutorial() //tutorial
    {
        StartCoroutine(LoadNextLevel(1));
    }

    public void loadLevel() //level
    {
        StartCoroutine(LoadNextLevel(2));
    }

    public void loadEnd() //endscreen
    {
        StartCoroutine(LoadNextLevel(3));
    }

    public void fail() //fail
    {
        StartCoroutine(LoadNextLevel(4));
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Credits()
    {
        StartCoroutine(LoadNextLevel(5));
    }

    IEnumerator LoadNextLevel(int LevelIndex)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(LevelIndex);
    }
}
