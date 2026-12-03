using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    public Color highlight_color;
    private bool is_highlighted = false;
    private Material material;
    public float pulseTime = 3f;
    public Rigidbody2D rb;

    void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    public void setHighlight(bool set_highlight)
    {
        is_highlighted = set_highlight;

        if (set_highlight)
        {
            gameObject.GetComponent<Movement>().enabled = false;
            rb.linearVelocity = Vector3.zero;
        }

        if (!set_highlight)
        {
            material.color = Color.white;
            gameObject.GetComponent<Movement>().enabled = true;
            pulseTime = 3f;
        }
    }

    void Update()
    {
        if (is_highlighted)
        {
            var ratio = Mathf.Abs(Mathf.Sin(Time.time * 4f));
            material.color = Color.Lerp(Color.white, highlight_color, ratio);
            pulseTime -= Time.deltaTime;

            if(pulseTime <= 0.00f)
            {
                setHighlight(false);
            }
        }
    }
}
