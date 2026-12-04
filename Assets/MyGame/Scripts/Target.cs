
using UnityEngine;
using UnityEngine.EventSystems;

// Art des Ziels: normale Ziele geben Punkte, das Power-up startet eine Spezialwirkung
public enum TargetType
{
    Normal,
    PowerUp
}

public class Target : MonoBehaviour, IPointerClickHandler
{
    public GameManager gameManager;
    public int points;

    [Tooltip("Normal = Punkte, PowerUp = startet die Power-up-Wirkung")]
    public TargetType type = TargetType.Normal;

    [Tooltip("Geschwindigkeit in UI-Einheiten (Pixel) pro Sekunde")]
    public float speed = 150f;

    [Tooltip("Nach wie vielen Sekunden das Ziel automatisch verschwindet")]
    public float lifetime = 3f;

    private Vector2 direction;
    private RectTransform rectTransform;
    private RectTransform parentRect;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        rectTransform = GetComponent<RectTransform>();
        // Spielbereich = ganzer Canvas (ParentTargets selbst ist nur 100x100 groß
        // und liegt in der Mitte des Canvas, daher passen die Koordinaten zusammen)
        parentRect = GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>();

        // Zufällige Bewegungsrichtung (Länge 1, damit "speed" die echte Geschwindigkeit ist)
        direction = Random.insideUnitCircle.normalized;
        if (direction == Vector2.zero)
        {
            direction = Vector2.right;
        }

        // Ziel wird nach "lifetime" Sekunden entfernt.
        // Vorher waren es fix 2 Sekunden - etwas länger, damit man bewegte Ziele noch treffen kann.
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        Vector2 position = rectTransform.anchoredPosition;

        // Time.deltaTime -> Bewegung ist unabhängig von der Bildrate
        // SpeedMultiplier ist 1 normal und 1.5 während das Power-up aktiv ist
        position += direction * speed * gameManager.SpeedMultiplier * Time.deltaTime;

        // Spielbereich = Größe des Canvas minus halbe Zielgröße
        float halfWidth = parentRect.rect.width / 2f - rectTransform.rect.width / 2f;
        float halfHeight = parentRect.rect.height / 2f - rectTransform.rect.height / 2f;

        // Am linken/rechten Rand umdrehen
        if (position.x >= halfWidth)
        {
            position.x = halfWidth;
            direction.x = -Mathf.Abs(direction.x);
        }
        else if (position.x <= -halfWidth)
        {
            position.x = -halfWidth;
            direction.x = Mathf.Abs(direction.x);
        }

        // Am oberen/unteren Rand umdrehen
        if (position.y >= halfHeight)
        {
            position.y = halfHeight;
            direction.y = -Mathf.Abs(direction.y);
        }
        else if (position.y <= -halfHeight)
        {
            position.y = -halfHeight;
            direction.y = Mathf.Abs(direction.y);
        }

        rectTransform.anchoredPosition = position;
    }

    // Klick funktioniert auch während der Bewegung, weil das UI-Element mitwandert
    public void OnPointerClick(PointerEventData eventData)
    {
        // Nach Rundenende geben Ziele keine Punkte mehr
        if (!gameManager.IsRunning)
        {
            return;
        }

        if (type == TargetType.PowerUp)
        {
            // Power-up: Wirkung starten (inkl. Sound + Trefferanimation)
            gameManager.PowerUpHit(transform.position);
        }
        else
        {
            // Treffer an den GameManager melden: Punkte + Sound + Trefferanimation
            gameManager.TargetHit(transform.position, points);
        }

        Destroy(gameObject);
    }
}
