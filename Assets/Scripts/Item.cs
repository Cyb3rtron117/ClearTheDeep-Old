using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Item : MonoBehaviour
{
    public Transform teleportPos;   //place where to teleport to 
    public int value; //how valuable is it, how many points will it give
    public Rigidbody2D rb; //going to use which rigidbody

    public Sprite barrel1;
    public Sprite barrel2;
    public Sprite barrel3;
        
    private bool meHeld = false;

    public InputAction holdAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        holdAction = InputSystem.actions.FindAction("Grab");

        //hasItem = GameObject.Find("Object").GetComponent<Component (like a script)>().thing;        
        teleportPos = GameObject.Find("Hand").GetComponent<Transform>(); //gets the position of the player's hand and stores it in the teleport position
        print(teleportPos);

        value = Random.Range(1, 4); //determines how valuable the scrap is on a scale of 1-3 (4 is excluded in the randomiser apparently)
        
        switch (value) //switch to check the 3 different cases
        {
            case 1: //if it has a value of 1, it will have a grey colour and a gravity scale of 1 (light)
                //gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6226415f, 0.6097188f, 0.6097188f);
                gameObject.GetComponent<SpriteRenderer>().sprite = barrel1;
                rb.gravityScale = 1;
                break;           
            case 2: //if it has a value of 2, it will have a yellow-grey colour and a gravity scale of 2 (heavier)
                //gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6226415f, 0.6097188f, 0.468f);
                gameObject.GetComponent<SpriteRenderer>().sprite = barrel2;
                rb.gravityScale = 2;
                break;
            case 3: //if it has a value of 3, it will have a yellowish colour and a gravity scale of 3 (heaviest)
                //gameObject.GetComponent<SpriteRenderer>().color = new Color(0.6226415f, 0.6097188f, 0.366f);
                gameObject.GetComponent<SpriteRenderer>().sprite = barrel3;
                rb.gravityScale = 3;
                break;
        }

    }
// Update is called once per frame
void Update()
    {
       if (!holdAction.IsPressed()) //if player is not holding space, reset the holding time
       {
            Movement.ObjectHoldingTime = Movement.maxHoldTime;
       }       
       if (holdAction.WasReleasedThisFrame())
       {
           meHeld = false;
       }

    }
       

    private void OnTriggerStay2D(Collider2D trigger) //while the player is touching the scrap and holding space, it will count down how long you can still hold the scrap
    {                                                  //It will also teleport the scrap to the hand's location
        if(trigger.gameObject.tag == "Player" && holdAction.IsPressed() && Movement.ObjectHoldingTime > 0f)
        {
            if (Movement.holdingItem == false && meHeld == false)
            {
                Movement.holdingItem = true;
                meHeld = true;
                this.gameObject.transform.position = teleportPos.position; //teleport this object to the hand                                                                       
                Movement.ObjectHoldingTime -= Time.deltaTime;//minus one second from the holding time
            }
            if (Movement.holdingItem == true && meHeld == true)
            {
                meHeld = true;
                this.gameObject.transform.position = teleportPos.position; //teleport this object to the hand                                                                       
                Movement.ObjectHoldingTime -= Time.deltaTime;//minus one second from the holding time
            }
        }
        else if(trigger.gameObject.tag == "Player" && holdAction.IsPressed() && Movement.ObjectHoldingTime <= 0f)
        {
            meHeld = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) //if the scrap collides with the boat, it will print to the console.
                                                   //Then it will activate the spawner for new scrap, add score equal to its value to the scoreboard and delete itself
    {
        if(collision.gameObject.tag == "Boat") //if the object it collided with has the tag boat
        {
            print("collided");

            collision.gameObject.GetComponent<Spawner>().Spawn(); //gets the spawn function to activate in the object it collided with (boat)

            collision.gameObject.GetComponent<Score>().AddScore(value, 1); //adds a certain amount to the Addscore function in the object it collided with

            Movement.ObjectHoldingTime = Movement.maxHoldTime; //reset the object holding time

            Destroy(gameObject);
        }
    }
}
