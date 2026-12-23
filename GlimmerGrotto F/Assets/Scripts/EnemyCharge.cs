using UnityEngine;

// EnemyCharge: the angry Gloop's own behaviour (jam card "A second enemy"). It looks
// straight ahead; while it sees Fatih, it runs. Needs EnemyMovement on the same
// GameObject, which does the walking and the turning around.
public class EnemyCharge : MonoBehaviour
{
    [SerializeField] float sightRange = 6f;     // how far it sees, in units
    [SerializeField] float chargeFactor = 4f;   // times its walking speed

    EnemyMovement movement;
    int sightMask;     // what stops its look: rock and Fatih
    int playerLayer;   // the number of the Player layer

    void Start()
    {
        movement = GetComponent<EnemyMovement>();   // look it up once and keep it
        sightMask = LayerMask.GetMask("Ground", "Player");
        playerLayer = LayerMask.NameToLayer("Player");
    }

    void Update()
    {
        // Scale x is positive while it faces right and negative while it faces left.
        Vector2 ahead = new Vector2(Mathf.Sign(transform.localScale.x), 0f);

        // A ray is an invisible line; the hit is the first thing on it. Rock in
        // between? Then the hit is the rock, and the Gloop does not see Fatih.
        RaycastHit2D hit = Physics2D.Raycast(transform.position, ahead, sightRange, sightMask);
        bool seesPlayer = hit.collider != null && hit.collider.gameObject.layer == playerLayer;

        movement.SpeedFactor = seesPlayer ? chargeFactor : 1f;
    }
}
