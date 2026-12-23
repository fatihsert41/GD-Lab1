using System.Collections;   // IEnumerator lives in this namespace
using UnityEngine;

// EnemyHealth: an enemy that needs more than one star. Every hit makes it flash; the
// last one defeats it. An enemy without this script is defeated by a single star.
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int hitsLeft = 3;           // stars it takes to defeat it
    [SerializeField] float flashTime = 0.1f;     // seconds
    [SerializeField] Color flashColor = Color.red;

    SpriteRenderer spriteRenderer;
    Color normalColor;   // its own colour, from the prefab

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();   // look it up once and keep it
        normalColor = spriteRenderer.color;
    }

    // Bullet calls this when a star hits the enemy.
    public void TakeHit()
    {
        hitsLeft--;
        if (hitsLeft <= 0)
        {
            Destroy(gameObject);   // that was the last one
            return;
        }
        StartCoroutine(Flash());   // still there: show that the star hurt
    }

    IEnumerator Flash()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashTime);
        spriteRenderer.color = normalColor;
    }
}
