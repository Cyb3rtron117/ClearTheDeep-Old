using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.InputSystem;

public class Tutorialitem : MonoBehaviour
{
    public Transform teleportPos;
    public bool meHeld = false;
    public int value;

    public GameObject myText;

    public float TextOffset = 1.4f;
    public int barrelAmt;

    public InputAction holdAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        holdAction = InputSystem.actions.FindAction("Grab");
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

        Vector3 place = new Vector3(transform.position.x, transform.position.y + TextOffset, transform.position.z);

        myText.transform.position = place;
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

            collision.gameObject.GetComponent<Score>().AddScore(value, barrelAmt); 
            myText.SetActive(false);

            Movement.ObjectHoldingTime = Movement.maxHoldTime; //reset the object holding time

            Destroy(gameObject);
        }
    }
}
