
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;

    [Header("Runde")]
    [Tooltip("Dauer einer Runde in Sekunden")]
    public float roundDuration = 60f;

    [Tooltip("Ab dieser Punktzahl hat man Weihnachten gerettet (ersetzt die alte 10-Treffer-Regel)")]
    public int pointsToSaveChristmas = 20;

    [Header("Ergebnis-Bilder (werden im WinImage angezeigt)")]
    [Tooltip("Ab pointsToSaveChristmas Punkten")]
    public Sprite savedChristmasSprite;

    [Tooltip("0 bis unter pointsToSaveChristmas Punkte")]
    public Sprite notEnoughPresentsSprite;

    [Tooltip("Negativer Punktestand (zu viele Rentiere/Wichtel getroffen)")]
    public Sprite reindeerSprite;

    [Header("Treffer-Feedback (P05)")]
    [Tooltip("AudioSource mit dem Treffer-Sound (z. B. laser_01). Play On Awake aus!")]
    public AudioSource hitSound;

    [Tooltip("Partikeleffekt als Vorlage (z. B. CFXR3 Hit Ice B). Wird bei jedem Treffer kopiert.")]
    public GameObject hitEffect;

    [Tooltip("Nach wie vielen Sekunden eine Effekt-Kopie spätestens entfernt wird")]
    public float hitEffectLifetime = 3f;

    [Header("UI (wird automatisch erzeugt, wenn leer)")]
    public Text timerText;
    public Text resultText;
    public Button restartButton;

    private int score = 0;
    private float timeLeft;

    // Spielzustand: läuft die Runde gerade?
    private bool isRunning = false;
    public bool IsRunning { get { return isRunning; } }

    private void Start()
    {
        // Die Vorlage selbst soll nicht sichtbar sein, nur ihre Kopien bei Treffern
        if (hitEffect != null)
        {
            hitEffect.SetActive(false);
        }

        CreateMissingUI();
        StartRound();
    }

    private void Update()
    {
        // Every shoot (clicking left mouse button) produces a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }

        if (isRunning)
        {
            // Countdown: Time.deltaTime = vergangene Sekunden seit dem letzten Frame
            timeLeft -= Time.deltaTime;

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                EndRound();
            }

            UpdateTimerText();
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            // Alternative zum Button: R startet eine neue Runde
            StartRound();
        }
    }

    // Startet (oder startet neu) eine Runde: Zeit und Punkte zurücksetzen.
    public void StartRound()
    {
        RemoveAllTargets();

        score = 0;
        scoreText.text = score.ToString();

        timeLeft = roundDuration;
        UpdateTimerText();

        winSprite.SetActive(false);
        resultText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);

        isRunning = true;

        CancelInvoke("Spawn");
        InvokeRepeating("Spawn", 1f, 1f);
    }

    // Wird aufgerufen, wenn die Zeit abgelaufen ist.
    private void EndRound()
    {
        isRunning = false;

        // Keine neuen Ziele mehr
        CancelInvoke("Spawn");

        // Vorhandene Ziele entfernen (sie geben ohnehin keine Punkte mehr, siehe IncrementScore)
        RemoveAllTargets();

        // Die alte 10-Treffer-Regel beendet die Runde nicht mehr vorzeitig.
        // Stattdessen entscheidet am Ende der Punktestand, welches Ergebnis-Bild kommt.
        ShowResultImage(GetResultSprite());

        resultText.text = "Punkte: " + score;
        resultText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
    }

    // Wählt das passende Ergebnis-Bild zum Punktestand.
    private Sprite GetResultSprite()
    {
        if (score >= pointsToSaveChristmas)
        {
            return savedChristmasSprite;      // z. B. 20 oder mehr
        }
        else if (score >= 0)
        {
            return notEnoughPresentsSprite;   // 0 bis 19
        }
        else
        {
            return reindeerSprite;            // negativ
        }
    }

    private void ShowResultImage(Sprite sprite)
    {
        Image image = winSprite.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        winSprite.SetActive(sprite != null);
    }

    // Spawn a random target at a random position.
    private void Spawn()
    {
        if (!isRunning)
        {
            return;
        }

        // Random position
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        // Random target type with different probabilities
        int randomNumber = Random.Range(0, 100);

        GameObject randomTarget;

        if (randomNumber < 50)
        {
            randomTarget = targets[0]; // 50% Rentier
        }
        else if (randomNumber < 80)
        {
            randomTarget = targets[1]; // 30% Weihnachtsfee
        }
        else
        {
            randomTarget = targets[2]; // 20% Geschenk
        }

        // Create target
        GameObject newTarget = Instantiate(randomTarget, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    // Wird von Target aufgerufen, wenn ein Ziel angeklickt wurde (Treffer-Ereignis).
    // Hier hängen Punkte, Treffer-Sound und Treffer-Animation zusammen.
    public void TargetHit(Vector3 targetPosition, int points)
    {
        // Nach Rundenende: kein Punkt, kein Sound, kein Effekt
        if (!isRunning)
        {
            return;
        }

        IncrementScore(points);
        PlayHitSound();
        PlayHitEffect(targetPosition);
    }

    private void PlayHitSound()
    {
        if (hitSound == null)
        {
            return;
        }

        // Neu starten, damit auch schnelle Treffer hintereinander hörbar sind
        hitSound.Stop();
        hitSound.Play();
    }

    private void PlayHitEffect(Vector3 targetPosition)
    {
        if (hitEffect == null)
        {
            return;
        }

        // Gleiche x/y-Position wie das Ziel, aber z der Vorlage:
        // so liegt der Effekt vor dem Canvas und ist sichtbar (orthografische Kamera).
        Vector3 position = new Vector3(targetPosition.x, targetPosition.y, hitEffect.transform.position.z);

        GameObject effect = Instantiate(hitEffect, position, hitEffect.transform.rotation);
        effect.SetActive(true);

        // Sicherheitshalber aufräumen, falls der Effekt sich nicht selbst entfernt
        Destroy(effect, hitEffectLifetime);
    }

    // Is called in the Target class and receives the target's point value.
    public void IncrementScore(int points)
    {
        // Nach Rundenende zählen Klicks nicht mehr
        if (!isRunning)
        {
            return;
        }

        score += points;
        scoreText.text = score.ToString();
    }

    private void UpdateTimerText()
    {
        // Aufrunden, damit "1" angezeigt wird, solange noch Zeit übrig ist
        timerText.text = "Zeit: " + Mathf.CeilToInt(timeLeft);
    }

    private void RemoveAllTargets()
    {
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }
    }

    // Erzeugt Timer-Text, Ergebnis-Text und Neustart-Button per Code,
    // falls sie nicht im Inspector zugewiesen wurden.
    private void CreateMissingUI()
    {
        Transform canvas = scoreText.canvas.transform;
        Font font = scoreText.font;

        if (timerText == null)
        {
            timerText = CreateText("TimerText", canvas, font, 40,
                new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(0f, 1f), TextAnchor.UpperLeft);
        }

        if (resultText == null)
        {
            resultText = CreateText("ResultText", canvas, font, 48,
                new Vector2(0.5f, 0.5f), new Vector2(0f, -75f), new Vector2(0.5f, 0.5f), TextAnchor.MiddleCenter);
            resultText.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 80f);
            resultText.raycastTarget = false;
        }

        if (restartButton == null)
        {
            GameObject buttonObject = DefaultControls.CreateButton(new DefaultControls.Resources());
            buttonObject.name = "RestartButton";
            buttonObject.transform.SetParent(canvas, false);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(0f, -150f);
            rect.sizeDelta = new Vector2(240f, 60f);

            Text label = buttonObject.GetComponentInChildren<Text>();
            label.text = "Neue Runde";
            label.font = font;
            label.fontSize = 28;

            restartButton = buttonObject.GetComponent<Button>();
        }

        restartButton.onClick.AddListener(StartRound);

        // Ergebnis und Button sollen vor den Zielen liegen
        resultText.transform.SetAsLastSibling();
        restartButton.transform.SetAsLastSibling();
    }

    private Text CreateText(string name, Transform parent, Font font, int size,
        Vector2 anchor, Vector2 position, Vector2 pivot, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300f, 60f);

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.color = scoreText.color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }
}
