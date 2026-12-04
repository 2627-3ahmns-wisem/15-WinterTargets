using UnityEngine;

// Reine C#-Klasse (kein MonoBehaviour) für die Zeitbegrenzung des Power-ups.
// Weil sie nicht von Unity-Frames abhängt, kann man sie direkt testen:
//   var t = new PowerUpTimer();  t.Activate(5f);  t.Tick(2f);  -> RemainingTime == 3, IsActive == true
//   t.Tick(10f);                                               -> RemainingTime == 0, IsActive == false
public class PowerUpTimer
{
    private float remainingTime;

    public float RemainingTime { get { return remainingTime; } }

    public bool IsActive { get { return remainingTime > 0f; } }

    // Startet die Wirkung. Ein weiteres Power-up während der Wirkung
    // setzt die Restzeit wieder auf die volle Dauer (keine Addition).
    public void Activate(float duration)
    {
        remainingTime = Mathf.Max(0f, duration);
    }

    // Lässt die Zeit ablaufen (z. B. mit Time.deltaTime aufrufen).
    public void Tick(float deltaTime)
    {
        if (!IsActive)
        {
            return;
        }

        remainingTime = Mathf.Max(0f, remainingTime - deltaTime);
    }

    // Beendet die Wirkung sofort (Rundenstart / Rundenende).
    public void Reset()
    {
        remainingTime = 0f;
    }
}
