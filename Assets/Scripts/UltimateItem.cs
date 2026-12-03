using UnityEngine;
using UnityEngine.InputSystem;

public class UltimateItem : MonoBehaviour //everything here is the same as the normal item. But the value, colour and gravity are predetermined.
                                          //It also doesnt activate the spawner. It runs the BigScore function instead of the regular score function
{
    public Transform teleportPos;
    public int value;
    public Rigidbody2D rb;

    private bool meHeld = false;

    public InputAction holdAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        holdAction = InputSystem.actions.FindAction("Grab");

        //hasItem = GameObject.Find("Object").GetComponent<Component (like a script)>().thing;
        teleportPos = GameObject.Find("Hand").GetComponent<Transform>();
        print(teleportPos);

        value = 10;
        rb.gravityScale = 5;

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


    private void OnTriggerStay2D(Collider2D trigger)
    {
        if (trigger.gameObject.tag == "Player" && holdAction.IsPressed() && Movement.ObjectHoldingTime > 0f)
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
        else if (trigger.gameObject.tag == "Player" && holdAction.IsPressed() && Movement.ObjectHoldingTime <= 0f)
        {
            meHeld = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Boat")
        {
            print("collided");            

            collision.gameObject.GetComponent<Score>().AddScore(value, 10);

            Movement.ObjectHoldingTime = Movement.maxHoldTime; //reset the object holding time

            Destroy(gameObject);
        }
    }
}
