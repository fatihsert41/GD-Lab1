using UnityEngine;

// Bullet: a star that Fatih fires. It flies straight ahead, the way Fatih faced
// when he fired, defeats the enemy it hits and sticks in a wall for a moment.
// Needs a Dynamic Rigidbody 2D (Gravity Scale 0) and a Circle Collider 2D on the
// same GameObject, which sits on the Bullet layer: it meets only Ground and Enemy.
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

    // Unity sends this message when this collider starts touching another one.
    // The Bullet layer meets only Ground and Enemy: this is a wall or an enemy.
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // A tough enemy counts its hits itself; any other is gone at once.
            EnemyHealth health = collision.gameObject.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeHit();
            }
            else
            {
                Destroy(collision.gameObject);
            }

            Destroy(gameObject);   // either way, the star is used up
            return;
        }

        Destroy(gameObject, 1f);   // a wall: stick in it for a second, then go
    }
}
