using UnityEngine;

// Bullet: a star that Fatih fires. It flies straight ahead, the way Fatih faced
// when he fired, at a steady speed.
public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;   // units per second

    Rigidbody2D body;   // moves the star; no gravity acts on it
    float xSpeed;       // the star's velocity along x: + right, - left

    void Start()
    {
        body = GetComponent<Rigidbody2D>();   // look it up once and keep it

        // The scene holds one PlayerMovement, Fatih's. Searching the scene is
        // slow, so the star does it once, as it appears, and never in Update.
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

        // Fatih's scale x is 1 while he faces right and -1 while he faces left.
        xSpeed = player.transform.localScale.x * bulletSpeed;
    }

    void Update()
    {
        // Straight ahead at a steady speed, never up or down.
        body.linearVelocity = new Vector2(xSpeed, 0f);
    }
}
