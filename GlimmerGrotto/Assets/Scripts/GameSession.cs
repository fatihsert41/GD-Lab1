using System.Collections;            // IEnumerator lives in this namespace
using UnityEngine;
using UnityEngine.SceneManagement;   // SceneManager lives in this namespace

// GameSession: what the game remembers from one level to the next: for now,
// Fatih's lives. There is one GameSession in every level, but only one of them
// lives on: the first one keeps itself through every scene load, and each later
// copy removes itself (a singleton). Put the GameSession prefab at the top level
// of every level's Hierarchy.
public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;     // lives at the start of a game
    [SerializeField] float deathDelay = 1f;   // seconds of falling before a reload

    // Awake runs as soon as the object is created: before any Start.
    void Awake()
    {
        // How many GameSessions exist right now, this one included?
        int numGameSessions =
            FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;

        if (numGameSessions > 1)
        {
            Destroy(gameObject);   // one is in charge already: this copy goes
        }
        else
        {
            DontDestroyOnLoad(gameObject);   // the first one: keep it when scenes load
        }
    }

    // PlayerMovement calls this when Fatih is caught. Public, so that other
    // classes can call it.
    public void ProcessPlayerDeath()
    {
        StartCoroutine(RestartAfterDelay());   // the GameSession waits, not Fatih
    }

    IEnumerator RestartAfterDelay()
    {
        // Let the dying pose and the death kick play for a moment.
        yield return new WaitForSecondsRealtime(deathDelay);

        if (playerLives > 1)
        {
            TakeLife();   // lives to spare: lose one and try the level again
        }
        else
        {
            ResetGameSession();   // that was the last one: the whole game again
        }
    }

    void TakeLife()
    {
        playerLives--;   // the short way of writing playerLives = playerLives - 1;

        // The same level again, from the start.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    void ResetGameSession()
    {
        SceneManager.LoadScene(0);   // the first scene in the Scene List: Level1
        Destroy(gameObject);         // a fresh GameSession, in Level1, takes over
    }
}
