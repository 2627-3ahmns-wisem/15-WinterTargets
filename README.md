# Frosty Targets – 3AHMNS

Unity-Version: **6000.3.24f1**. Projekt: Frosty Targets.

## Projekt öffnen
1. Unity Hub öffnen, **Add project from disk** wählen und diesen Ordner auswählen.
2. Unity **6000.3.24f1** verwenden und den ersten Paketimport abwarten.
3. Szene `Assets/MyGame/Scenes/ShootingScene.unity` öffnen, **Play** drücken.
4. `Assets/MyGame/Scripts/GameManager.cs` und `Target.cs` untersuchen.

## Hinweis bei `UnityEngine.UI` / `Text`-Fehlern
Das Paket **Unity UI (uGUI)** ist unter `Packages/manifest.json` als `com.unity.ugui` eingetragen. Falls trotzdem CS0234 oder CS0246 erscheint: `Window > Package Management > Package Manager` öffnen und unter **In Project** prüfen, ob Unity UI geladen ist. Im Paketmanager **Refresh/Resolve** ausführen; gegebenenfalls Unity schließen und den Ordner `Library` löschen, dann erneut öffnen. Nicht die `using UnityEngine.UI`-Zeile entfernen: sie wird für die vorhandene Punkteanzeige gebraucht.

## Unterricht
Das vorhandene Spawning, der Score und der Sieg bei zehn Treffern sind **Ausgangscode**. Schüler:innen erweitern diese Mechaniken anhand der GitHub-Issues. Der Erstimport ist eine Ausgangsversion; keine Aufgaben sind vorweg implementiert.


Dokumentation der Ausgangsversion:

Das GameManager Skript startet das Spiel und erstellt jede Sekunde ein neues Target an einer zufälligen Position. Das Target Skript stellt eine Verbindung mit dem GameManager her damit es mit ihm kommunizieren kann.

Durch InvokeRepeating wird wiederholt die Spawn Methode aufgerufen, die ein Target auf einer beliebigen Position erscheinen lässt. Klickt der Player jetzt mit der Maus auf das Objekt wird die OnMouseDown Methode ausgeführt, die die IncrementScore Methode im GameManager aufruft und das angeklickte GameObjekt zerstört. Durch die IncrementScore Methode wird der Score um eins erhöht und als String dargestellt. Beim Mausklick wird ebenfalls ein shooting sound abgespielt, was in der Update Methode festgelegt ist.  

Erreicht der Score nun einen Wert von über 10, wird im if(score>=10) Statement festgelegt, dass "win" zutreffen sollte und damit auch die dazugehörige Grafik eingespielt werden soll. In Update wird diese Information genutzt um im if(win) Statement das kontinuierliche Spawnen von Targets zu deaktivieren.

## P05 – Winterliches Design, Treffer-Sound und Trefferanimation

### Was umgesetzt wurde
- **Hintergrund:** winterliche Aquarell-Landschaft mit Polarlicht (`Sprites/watercolor-winter-landscape/6115537.jpg`) statt der Insel.
- **Ziele:** drei unterscheidbare Aquarell-Sprites – Rentier (−10 Punkte), Wichtel (−5 Punkte), Geschenk (+20 Punkte).
- **Atmosphäre:** fallende Sterne/Schnee als Partikeleffekt (`CFXR4 Falling Stars`).
- **Treffer-Sound:** `laser_01.wav` (AudioSource `laser_01`, *Play On Awake* aus). Zusätzlich zum vorhandenen Schuss-Sound, der bei jedem Mausklick kommt.
- **Trefferanimation:** Eis-Partikeleffekt `CFXR3 Hit Ice B (Air)` an der Position des getroffenen Ziels.

### Verbindung mit dem C#-Trefferereignis
1. `Target.OnPointerClick()` wird aufgerufen, wenn ein Ziel angeklickt wird.
2. Das Ziel meldet den Treffer mit `gameManager.TargetHit(transform.position, points)`.
3. `GameManager.TargetHit()` prüft, ob die Runde läuft, und löst dann aus:
   - `IncrementScore(points)` – Punkte
   - `PlayHitSound()` – Treffer-Sound
   - `PlayHitEffect(position)` – Kopie des Eis-Effekts an der Trefferstelle (wird nach `hitEffectLifetime` Sekunden entfernt)

Die Effekt-Vorlage in der Szene ist deaktiviert; bei jedem Treffer wird eine aktive Kopie erzeugt. Nach Rundenende gibt es weder Punkte noch Sound noch Effekt.

### Asset-Quellen und Lizenzen
| Asset | Datei(en) | Quelle / Urheber | Lizenz |
|---|---|---|---|
| Partikeleffekte (Treffer-Eis, fallende Sterne) | `Assets/JMO Assets/Cartoon FX Remaster/` | „Cartoon FX Remaster Free“ von Jean Moreno (JMO), Unity Asset Store: https://assetstore.unity.com/packages/p/cartoon-fx-remaster-free-109565 | Standard Unity Asset Store EULA (laut mitgelieferter Readme auch kommerziell nutzbar) |
| Treffer-Sound | `Assets/ShootingSound/laser_01.wav` | Sound-Paket „Shooting Sound“, Kontakt laut ReadMe: 4crain@gmail.com – **Link zur Download-Seite ergänzen** | Laut ReadMe: „free / freely usable, do not resell“ |
| Schuss-Sound | `Assets/MyGame/Sounds/shoot.wav` | Teil des Ausgangsprojekts | – |
| Hintergrund Winterlandschaft | `Assets/MyGame/Sprites/watercolor-winter-landscape/6115537.jpg` (+ .eps/.ai) | **Quelle/Urheber ergänzen** (z. B. Freepik-Link und Autor) | **Lizenz ergänzen** (bei Freepik Free: Namensnennung nötig) |
| Ziel: Rentier | `shooterchrsm_cheerful-reindeer-clipart-…_52242825.png` | **Quelle/Urheber ergänzen** | **Lizenz ergänzen** |
| Ziel: Geschenk | `shooterchrsm_watercolor-gift-box-with-elegant-bow_60810505.png` | **Quelle/Urheber ergänzen** | **Lizenz ergänzen** |
| Ziel: Wichtel | `shooterchrsm_watercolor-scandinavian-christmas-gnome-christmas_27181543.png` | **Quelle/Urheber ergänzen** | **Lizenz ergänzen** |
| Ergebnis-Schriftzüge (Aquarell) | `aquarell_*.png` | Selbst erstellt (mit KI-Unterstützung durch Claude generiert) | eigene Assets |
