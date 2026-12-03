using UnityEngine;
using TMPro;

public class Fail : MonoBehaviour
{
    public TMP_Text Text; //textbox to use
    int scrapScore; //variable to see how much scrap the player got
    int failScore; //variable to see how many points the player got

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scrapScore = Score.totalCount; //sets this variable to the player's scrap count
        failScore = Score.totalScore; //sets this variable to the player's points count

        print(scrapScore);

        string Text = scrapScore.ToString(); //turns the scrap score into text
        Text = failScore.ToString();         //turns the score into text
    }

    // Update is called once per frame
    void Update()
    {
        if (scrapScore == 0)
        {
            Text.SetText("Wow\n...\nYou did nothing\nWhy did you press play?"); //if you collected no scrap, it will say this
        }
        else if (scrapScore <= 15) //if you collected 1-15 scrap, it will say this
        {
            Text.SetText("You ran out of time and only collected " + scrapScore + " items and got " + failScore + " points\nYou can do better!"); 
        }
        else //if you collected 16+ scrap, it will say this
        {
            Text.SetText("You were so close!\nBut you ran out of time and only collected " + scrapScore + " items and got " + failScore + " points\nBetter luck next time!");
        }
        // to make a line break I used "\n"
    }
}
