using UnityEngine;
using TMPro;

public class EndScore : MonoBehaviour
{
    public TMP_Text Text;    //textbox to use
    int finalScore; //the players final score
    int barrelCount;
    public float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {    
        finalScore = Score.totalScore; //sets this to the players actual score

        barrelCount = Score.totalCount;
        
        timer = Timer.timerCount;

        print(finalScore);

        string Text = finalScore.ToString(); // converts the value to text                                             
        
    }

    // Update is called once per frame
    void Update()
    {
        Text.SetText("You got " + finalScore + " points and collected " + barrelCount + " items!\nYou had " + timer.ToString("00.00") + "s left!"); //changes the text in the textbox to this.
                                                                                                                                  //The timer is rounded to 2 decimals
    }
}
