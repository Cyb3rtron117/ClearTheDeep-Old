using UnityEngine;

public class sub : MonoBehaviour
{
    public Animator subAnim;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            subAnim.SetBool("go", true);
        }
    }    
}
