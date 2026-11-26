
using UnityEngine;
using UnityEngine.EventSystems;

public class Target : MonoBehaviour, IPointerClickHandler
{
    public GameManager gameManager;
    public int points;

    private void Start()
    {
        // Create a reference to the GameManager script.
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        Destroy(gameObject, 2f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Call IncrementScore() and pass the target's point value.
        gameManager.IncrementScore(points);

        Destroy(gameObject);
    }
}

