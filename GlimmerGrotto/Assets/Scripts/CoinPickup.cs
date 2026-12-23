using UnityEngine;

// CoinPickup: a coin that Fatih collects by touching it. It plays a sound and
// disappears. Needs a Collider 2D with Is Trigger on the same GameObject, which
// sits on the Interactables layer: it meets only the Player layer.
public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;   // SFX: sound effect
    [SerializeField] float sfxVolume = 0.5f;    // 0 is silent, 1 is full volume

    bool wasCollected;   // true once Fatih has the coin: it counts only once

    // Unity sends this message when another collider enters this trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // only Fatih collects coins
        if (wasCollected) return;   // his second collider: the coin is taken already

        wasCollected = true;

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
