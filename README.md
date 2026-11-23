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