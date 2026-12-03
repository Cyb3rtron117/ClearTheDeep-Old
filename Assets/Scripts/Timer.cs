using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public int count; //variable used later to know how many scrap the player collected
    public float totalTime = 90f; //how long the timer runs
    public TMP_Text timerText; //the text box to be used
    public GameObject canvasObject;

    public static float timerCount; //variable accessable from other scripts/scenes

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        count = Score.totalCount; //count is set to the amount of scrap the player collected - from another script

        timerText.SetText(totalTime.ToString("00.00") + "s"); //sets the text in the textbox to the timer, with 2 decimal points

        if (count < 20 && totalTime > 0f) //if the player has less than 20 scrap and more than 0 seconds, do this
        {
            totalTime -= Time.deltaTime; //timer counts down
            timerCount = totalTime; //sets the static variable to the same count
        }
        
        if(totalTime <= 0f) //if the timer is at 0, load the fail screen
        {
            canvasObject.GetComponent<UIManager>().fail();
        }
    }
}
