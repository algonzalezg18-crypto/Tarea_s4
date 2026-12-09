using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    public int force;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(transform.right *force, ForceMode2D.Impulse);
        Destroy(gameObject, 2f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            Debug.Log("Auch!!");

        }
    }
}