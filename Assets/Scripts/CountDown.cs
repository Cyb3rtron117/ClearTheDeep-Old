using TMPro;
using UnityEngine;

public class CountDown : MonoBehaviour
{
    public GameObject player;

    public GameObject TextForScore;
    public GameObject TextForTimer;
    public GameObject TextForPause;

    public TMP_Text countdownText;
    public GameObject countdown;

    public float countTime = 3.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countdownText.SetText("3");
    }

    // Update is called once per frame
    void Update()
    {
        if (countTime > 0.00f)
        {
            countTime -= Time.deltaTime;
        }

        if(countTime < 2.5 && countTime > 2f)
        {
            countdownText.SetText("2");
        }
        if (countTime < 1.5 && countTime > 1f)
        {
            countdownText.SetText("1");
        }

        if (countTime < 0.5 && countTime > 0f)
        {
            countdownText.SetText("GO!");
        }
        if (countTime < 0.00f)
        {
            TextForScore.SetActive(true);
            TextForTimer.SetActive(true);
            TextForPause.SetActive(true);

            player.GetComponent<Movement>().enabled = true;            
            countdown.SetActive(false);
        }
    }
}
