using UnityEngine;
using UnityEngine.SceneManagement;

public class Scenefade : MonoBehaviour
{
    

    // Update is called once per frame
    void Update()
    {
        
    }

    public void loadMainMenu()
    {
        SceneManager.LoadScene("Start");
    }

    public void loadLevel()
    {
        SceneManager.LoadScene("Level");
    }

    public void loadTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }


    public void loadEnd()
    {
        SceneManager.LoadScene("End");
    }

    public void fail()
    {
        SceneManager.LoadScene("Fail");
    }
}
