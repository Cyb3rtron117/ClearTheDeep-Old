using UnityEngine;

public class Arrow : MonoBehaviour
{
    public GameObject player;
    public Transform boat;
    public float offset = 1f;

    void Update()
    {
        transform.localScale = player.transform.localScale;

        Vector2 direction = new Vector2(boat.position.x - player.transform.position.x, boat.position.y - (player.transform.position.y - offset));
        

        transform.up = direction;
        
    }
}
