using UnityEngine;

// EnemyMovement: walks an enemy along its platform and turns it around where the
// ground ends. Needs a trigger Box Collider 2D, the edge sensor, that reaches
// from the enemy's front edge down into the ground.
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;   // units per second: + right, - left

    // Another script on the enemy can make it faster for a while: 1 is its normal speed.
    public float SpeedFactor { get; set; } = 1f;

    Rigidbody2D body;   // a Kinematic body: it moves only when we tell it to

    void Start()
    {
        body = GetComponent<Rigidbody2D>();   // look it up once and keep it
        FlipFacing();   // face the way we start walking
    }

    void Update()
    {
        // The whole movement: sideways at moveSpeed, never up or down.
        body.linearVelocity = new Vector2(moveSpeed * SpeedFactor, 0f);
    }

    // Unity sends this message when a trigger contact of this GameObject ends.
    // The Enemy layer only meets Ground, Player and Enemy (Part 4.3), so this is
    // nearly always the edge sensor leaving the ground (or Fatih leaving the
    // sensor). Either way: turn around.
    void OnTriggerExit2D(Collider2D other)
    {
        moveSpeed = -moveSpeed;   // the same speed, the other way
        FlipFacing();
    }

    void FlipFacing()
    {
        // The sprite faces right at scale x = 1; -1 mirrors it, edge sensor and all.
        // Only the sign changes: a bigger enemy keeps its size.
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Sign(moveSpeed) * Mathf.Abs(scale.x);
        transform.localScale = scale;
    }
}
