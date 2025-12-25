
using UnityEngine;

public class Trap : MonoBehaviour
{
    public float damage;

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.tag == "Player")
        {
            collision.GetComponent<Health>().takeDamage(damage);
        }
    }
}
