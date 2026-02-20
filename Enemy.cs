using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public float speed = 1f;
    //public GameObject border;
    float borderPosX;
    public Animator animator;
    public float attackInterval = 1f;
    float attackTimer = 0f;
    public float speedPerLevel = 0.2f;
    public int price = 1; // number of crystals given when destroyed


    private void Start()
    {
        speed += speedPerLevel * LevelController.level;
        borderPosX = Corn.singleton.transform.position.x;
    }

    void Update () 
    {
        float enemyPosX = transform.position.x;

        // Update timer
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }

        if (enemyPosX > borderPosX)
        {
            transform.position += -transform.right * speed * Time.deltaTime;
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);

            // Attack only when timer expires
            if (attackTimer <= 0)
            {
                Attack();
                attackTimer = attackInterval;
            }
        }
    }

    public void Attack()
    {
        Corn.singleton.TakeDamage();
    }

    public void TakeDamage()
    {
        health -= 1;

        if (health <= 0)
        {
            Die();
        }
    }

    // New method: handle death and give crystals
    public void Die()
    {
        Corn.singleton.AddCrystals(price); // give crystals to the player
        Destroy(gameObject); // destroy the enemy
    }

}
