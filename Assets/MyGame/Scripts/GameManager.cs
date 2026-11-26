
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;

    private int score = 0;
    private bool win = false;

    private void Start()
    {
        InvokeRepeating("Spawn", 1f, 1f);
    }

    private void Update()
    {
        // If the player hits 10 points, the player has won and spawning stops.
        if (win)
        {
            CancelInvoke("Spawn");
        }

        // Every shoot (clicking left mouse button) produces a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }
    }

    // Spawn a random target at a random position.
    private void Spawn()
    {
        Debug.Log("Spawn wird ausgeführt!");
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        GameObject randomTarget = targets[Random.Range(0, targets.Length)];

        GameObject newTarget = Instantiate(randomTarget, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
        Debug.Log("Erzeugtes Target: " + newTarget.name);
Debug.Log("Position: " + newTarget.transform.position);
    }

    // Is called in the Target class and receives the target's point value.
    public void IncrementScore(int points)
    {
        score += points;
        print(score);

        scoreText.text = score.ToString();

        if (score >= 10)
        {
            win = true;
            winSprite.SetActive(true);
        }
    }
}
