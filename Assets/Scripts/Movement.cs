using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{                                       //variables to be used
    public Rigidbody2D rb;    
    public float movementSpeed = 8;

    public bool leftPressed = false;
    public bool rightPressed = false;
    public bool upPressed = false;
    public bool downPressed = false;
    public bool isBoosting = false;

    public float boostTime;
    public const float maxBoostTime = 3f;

    public float Resistance; //to slow the player down when not pressing a key
    public static float ObjectHoldingTime; //time the player can hold an object for
    public static float maxHoldTime = 6f;
    public float heldTime;

    public static bool holdingItem = false;
    [SerializeField] private bool holding; //for the barrels to check if there is something being held

    public ParticleSystem bubbles;

    public GameObject playerHand;

    public Image boostBar; //For the UI
    public Image holdBar; //For the UI

    public InputAction moveAction;
    public InputAction sprintAction;
    public InputAction holdAction;


    public Vector2 moveValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostTime = maxBoostTime; //sets the boost time to 3 seconds
        ObjectHoldingTime = maxHoldTime;

        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        holdAction = InputSystem.actions.FindAction("Grab");
    }

    // Update is called once per frame
    void Update()                       //if the player presses a key, it sets the respective bool active or inactive
    {
        boostBar.fillAmount = boostTime / maxBoostTime; //sets the fill amount for the bars
        holdBar.fillAmount = ObjectHoldingTime / maxHoldTime;        

        if(holdAction.WasReleasedThisFrame())
        {
            Movement.holdingItem = false;
        }

        moveValue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveValue * movementSpeed;

        

        holding = holdingItem;
        heldTime = ObjectHoldingTime;
        playerHand.GetComponent<BoxCollider2D>().enabled = holdingItem;

        /*if (Input.GetKeyUp(KeyCode.Space))
        {
            Movement.holdingItem = false; //sets the static variable back to false so barrels can be picked up again
        }
                
        if (Input.GetKey(KeyCode.A))
        {
            leftPressed = true;
        }
        else
        {
            leftPressed = false;
        }

        if (Input.GetKey(KeyCode.D))
        {
            rightPressed = true;
        }
        else
        {
            rightPressed = false;
        }

        if (Input.GetKey(KeyCode.W))
        {
            upPressed = true;
        }
        else
        {
            upPressed = false;
        }

        if (Input.GetKey(KeyCode.S))
        {
            downPressed = true;
        }
        else
        {
            downPressed = false;
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            isBoosting = true;
        }
        else
        {
            isBoosting = false;
        }*/


    }

    private void FixedUpdate()
    {
                    
        if (moveValue.x < -0.1)
        {
            bubbles.enableEmission = true;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (moveValue.x > 0.1)
        {
            bubbles.enableEmission = true;
            transform.localScale = new Vector3(1, 1, 1);
        }        
        else
        {
            bubbles.enableEmission = false;
        }

        if (sprintAction.IsPressed())
        {
            Boost();
        }
        else
        {
            movementSpeed = 8;
        }
        if (!sprintAction.IsPressed() && boostTime < maxBoostTime) //slowly recharges the boost if the player is not pressing boost
        {
            boostTime += Time.deltaTime;
        }        
        



        /*if (leftPressed && !rightPressed)
        {
            rb.linearVelocityX = -movementSpeed; //going left
            transform.localScale = new Vector3(-1, 1, 1); //makes the cube flip around to face left
            bubbles.enableEmission = true;
        }

        if(rightPressed && !leftPressed)
        {
            rb.linearVelocityX = movementSpeed; //going right
            transform.localScale = new Vector3(1, 1, 1); //makes the cube flip around to face right
            bubbles.enableEmission = true;
        }

        if(!leftPressed & !rightPressed) //if the player is pressing nothing, it sets a certain amount of resistance so the player slows sown
        {            
            rb.linearDamping = Resistance;
            bubbles.enableEmission = false;
        }

        if (upPressed && !downPressed) //going up
        {
            rb.linearVelocityY = movementSpeed;
        }

        if (downPressed && !upPressed) //going down
        {
            rb.linearVelocityY = -movementSpeed;
        }

        if (!upPressed & !downPressed) //same as before, it will slow the player down
        {
            rb.linearDamping = Resistance;
        }

        if (isBoosting) //if the player is boosting, run the boost function, else set the movement speed back to default
        {
            Boost();
        }
        else
        {
            movementSpeed = 8;            
        }

        if (!isBoosting && boostTime < maxBoostTime) //slowly recharges the boost if the player is not pressing boost
        {
            boostTime += Time.deltaTime;
        }*/
    }

    void Boost()
    {
        if (boostTime > 0f) //if the timer is not zero, double the movement speed
        {
            movementSpeed = 12f;
            boostTime -= Time.deltaTime;
        }

        if (boostTime <= 0f) //if the timer is 0 or less, set the movement speed to the default
        {
            movementSpeed = 8f;
        }
    }

    
}
