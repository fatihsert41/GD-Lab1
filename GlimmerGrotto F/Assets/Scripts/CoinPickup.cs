using UnityEngine;

// CoinPickup: a coin that Fatih collects by touching it. It plays a sound and
// disappears. Needs a Collider 2D with Is Trigger on the same GameObject, which
// sits on the Interactables layer: it meets only the Player layer.
// The cave remembers: a coin that was taken before the level loaded again is only a
// faint trace, and cannot be taken a second time.
public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;   // SFX: sound effect
    [SerializeField] float sfxVolume = 0.5f;    // 0 is silent, 1 is full volume

    [SerializeField] Color traceColor = new Color(1f, 1f, 1f, 0.25f);   // alpha 0.25: faint

    string coinId;       // this coin's name in the GameSession's memory
    bool wasCollected;   // true once Fatih has the coin: it counts only once

    void Start()
    {
        // No two coins share both a level and a place, so together they name one coin.
        coinId = gameObject.scene.name + " " + transform.position;

        if (GameSession.Instance.RemembersCoin(coinId))
        {
            GetComponent<SpriteRenderer>().color = traceColor;
            GetComponent<Animator>().enabled = false;     // a trace does not spin
            GetComponent<Collider2D>().enabled = false;   // nor can it be touched
        }
    }

    // Unity sends this message when another collider enters this trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // only Fatih collects coins
        if (wasCollected) return;   // his second collider: the coin is taken already

        wasCollected = true;
        GameSession.Instance.RememberCoin(coinId);   // the cave remembers

        // A sound that outlives the coin. It is played where the camera is, so
        // that it is equally loud wherever the coin was. No clip yet? No sound.
        if (coinPickupSFX != null)
        {
            AudioSource.PlayClipAtPoint(coinPickupSFX, Camera.main.transform.position,
                                        sfxVolume);
        }

        Destroy(gameObject);   // the coin goes, not Fatih
    }
}
