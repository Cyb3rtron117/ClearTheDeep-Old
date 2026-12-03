using UnityEngine;

public class explosion : MonoBehaviour
{
    public GameObject mine;
    public void Die()
    {
        Destroy(mine);
    }
}
