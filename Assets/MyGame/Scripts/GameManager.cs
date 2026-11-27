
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

    [Tooltip("Ab dieser Punktzahl gilt die Runde am Ende als gewonnen (alte 10-Treffer-Regel)")]
    public int pointsToWin = 10;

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

        // Alte 10-Treffer-Regel: beendet die Runde NICHT mehr vorzeitig,
        // sondern entscheidet am Ende, ob die Runde gewonnen ist.
        bool won = score >= pointsToWin;
        winSprite.SetActive(won);

        resultText.text = (won ? "Gewonnen!" : "Zeit abgelaufen!") + "\nPunkte: " + score;
        resultText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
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
            resultText = CreateText("ResultText", canvas, font, 60,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(0.5f, 0.5f), TextAnchor.MiddleCenter);
            resultText.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 200f);
            resultText.raycastTarget = false;
        }

        if (restartButton == null)
        {
            GameObject buttonObject = DefaultControls.CreateButton(new DefaultControls.Resources());
            buttonObject.name = "RestartButton";
            buttonObject.transform.SetParent(canvas, false);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(0f, -110f);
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
