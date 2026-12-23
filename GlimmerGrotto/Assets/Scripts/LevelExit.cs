using System.Collections;            // IEnumerator lives in this namespace
using UnityEngine;
using UnityEngine.SceneManagement;   // SceneManager lives in this namespace

// LevelExit: the door at the end of a level. When Fatih walks into it, the next
// level loads, a moment later; after the last level comes the first one again.
// Needs a Collider 2D with Is Trigger on the same GameObject. Only an object
// with the tag Player can open the door.
public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f;   // seconds, in real time

    bool isLeaving;   // true once Fatih is on his way out: the door opens once

    // Unity sends this message when another collider enters this trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // only Fatih leaves the level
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
