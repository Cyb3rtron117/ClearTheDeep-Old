using UnityEngine;

public class Mines : MonoBehaviour
{
    public Animator anim;
    public GameObject Boat;
    public GameObject chains;
    public AudioSource explodeSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.SetBool("shouldExplode", false);
        Boat = GameObject.FindWithTag("Boat");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if((collision.gameObject.tag == "scrap") || (collision.gameObject.tag == "ultimateScrap"))
        {            
            if (collision.gameObject.tag == "scrap")
            {
                Boat.GetComponent<Spawner>().Spawn();
            }

            Destroy(collision.gameObject);

            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            chains.SetActive(false);


            int which = Random.Range(1, 4);
            anim.SetInteger("explosionNum", which);
            anim.SetBool("shouldExplode", true);
            
            explodeSound.Play();

        }
        if(collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PulseEffect>().setHighlight(true);

            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            chains.SetActive(false);


            int which = Random.Range(1, 4);
            anim.SetInteger("explosionNum", which);
            anim.SetBool("shouldExplode", true);

            explodeSound.Play();
        }

        if(collision.gameObject.tag == "tutorialItem")
        {
            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            chains.SetActive(false);


            int which = Random.Range(1, 4);
            anim.SetInteger("explosionNum", which);
            anim.SetBool("shouldExplode", true);

            explodeSound.Play();
        }
    }

}
