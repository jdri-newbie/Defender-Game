using UnityEngine;

public class Crossbow : MonoBehaviour
{
    [SerializeField] private GameObject arrowPrefab;
    public float shootInterval = 0.75f; // seconds between shots
    private float shootTimer = 0f;

    void Update()
    {
        // Countdown the timer
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }

        // Rotate and shoot only when the player is pressing
        if (Input.GetMouseButton(0))
        {
            // --- Rotate crossbow ---
            Vector2 mouseScreenPos = Input.mousePosition;
            Vector2 mouseScenePos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

            Vector2 bowPos = transform.position;
            Vector2 wantedDirection = mouseScenePos - bowPos;

            Vector2 defaultDirection = Vector2.up;
            float angle = Vector2.SignedAngle(defaultDirection, wantedDirection);

            transform.localEulerAngles = new Vector3(0f, 0f, angle);

            // --- Shoot arrow if timer expired ---
            if (shootTimer <= 0f)
            {
                Instantiate(arrowPrefab, transform.position, transform.rotation);
                shootTimer = shootInterval; // reset timer
            }
        }
    }
}
