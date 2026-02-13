using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Arrow speed

    void Start()
    {
        // Destroy the arrow after 3 seconds
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // Move the arrow forward in the direction it is facing
        transform.position += transform.up * speed * Time.deltaTime;
    }

    // Trigger collision with enemies
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Get the Enemy component from the object we collided with
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage();
            }
        }

        // Destroy the arrow after hitting anything
        Destroy(gameObject);
    }
}
