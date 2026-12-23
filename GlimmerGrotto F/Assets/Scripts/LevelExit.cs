using System.Collections;            // IEnumerator lives in this namespace
using UnityEngine;
using UnityEngine.SceneManagement;   // SceneManager lives in this namespace

// LevelExit: the door at the end of a level. When Fatih walks into it, the next
// level loads, a moment later; after the last level comes the first one again.
// Needs a Collider 2D with Is Trigger on the same GameObject. Only an object
// with the tag Player can open the door. A door can be locked (jam card "Locked
// door"): then it is dark, and opens only when every Gloop in the level is gone.
public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f;   // seconds, in real time

    [SerializeField] bool needsGloopsGone;        // locked while a Gloop is left?
    [SerializeField] Color lockedColor = new Color(0.35f, 0.35f, 0.45f);   // dark

    SpriteRenderer doorRenderer;   // draws the door
    Color openColor;               // the door's own colour, from the prefab
    EnemyMovement[] gloops;        // every Gloop that was here at the start

    bool isLeaving;   // true once Fatih is on his way out: the door opens once

    void Start()
    {
        doorRenderer = GetComponent<SpriteRenderer>();
        openColor = doorRenderer.color;

        // Searching the scene is slow: do it once. Every kind of Gloop counts.
        gloops = FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);
    }

    void Update()
    {
        doorRenderer.color = IsLocked() ? lockedColor : openColor;   // show it
    }

    bool IsLocked()
    {
        if (!needsGloopsGone) return false;   // this door has no lock

        foreach (EnemyMovement gloop in gloops)
        {
            if (gloop != null) return true;   // a destroyed object equals null
        }
        return false;   // all of them are gone
    }

    // Unity sends this message again and again while another collider is inside this
    // trigger. So the door also opens for Fatih when he is already standing in it.
    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // only Fatih leaves the level
        if (IsLocked()) return;   // a Gloop is left: the door stays shut
        if (isLeaving) return;   // his second collider, or a second visit: ignore it

        isLeaving = true;
        StartCoroutine(LoadNextLevel());   // start it, and carry on at once
    }

    // A coroutine: it can stop at a yield and go on from there later.
    IEnumerator LoadNextLevel()
    {
        // Wait here for levelLoadDelay seconds; the game runs on meanwhile.
        yield return new WaitForSecondsRealtime(levelLoadDelay);

        // The level that is playing now, and its number in the Scene List.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // The Scene List holds sceneCountInBuildSettings scenes, numbered from 0.
        // One past the last number? Then the game starts again at the first level.
        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}
