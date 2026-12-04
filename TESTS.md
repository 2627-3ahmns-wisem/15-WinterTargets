Dokumentation nach Abschluss der Core-Issues (P06)

Nach einer erneuten Projektöffnung folgen nun fünf Tests meines Spiels WinterTargets.

Test Nr. 1

Pred.: Ich werde meinen Punktestand gezielt unter null bringen, um die entsprechende Zielsprite zu testen. Erwartungsgemäß sollte nach Ablauf des Countdowns die Nachricht „Maybe next Christmas try to keep Santa's reindeer alive“ erscheinen. Zusätzlich sollten ein Restart-Button sowie der Endpunktestand angezeigt werden.

Docu.: Der vorhergesagte Fall tritt ein. Allerdings bemerke ich, dass sich die Hintergrundmusik, die ich in meinem GameManager eingefügt habe, nach jedem Klick erneut startet. Dieses Problem werde ich beheben. Die Objekte spawnen wie erwartet an zufälligen Positionen, erscheinen, bewegen sich und verschwinden wieder, sofern sie nicht zuvor angeklickt wurden. Der Restart-Button funktioniert ebenfalls.

Test Nr. 2

Pred.: Als Nächstes werde ich den Punktestand im Bereich von größer als 0 und kleiner als 20 ausprobieren. Nach Ablauf des Countdowns sollte die Zielsprite „You didn't collect enough presents“ angezeigt werden. Dies ist ein direkter Hinweis auf das Punktesystem, da es darum geht, möglichst viele Geschenke zu sammeln, um Weihnachten zu retten. Trifft man dabei einen Wichtel oder ein Rentier, werden Punkte abgezogen.

Docu.: Der vorhergesagte Fall tritt ein.

Test Nr. 3

Pred.: Um die letzte Zielsprite zu testen, werde ich meinen Punktestand über 20 erhöhen, um zu überprüfen, ob es tatsächlich möglich ist, Weihnachten zu retten. Die Nachricht sollte „You saved Christmas!“ lauten.

Docu.: Alles funktioniert wie erwartet. Allerdings erscheint mir das Spiel etwas zu einfach, da ein einzelnes Geschenk bereits 20 Punkte bringt. Deshalb werde ich den Punktewert für ein Geschenk auf 5 reduzieren.

Test Nr. 4

Pred.: Um den im Issue beschriebenen Grenzfall zu testen, werde ich genau in der Sekunde, in der der Countdown abläuft, ein Target anklicken. Ich vermute, dass es noch möglich sein wird, das Target zu zerstören, da mein Countdown nach Ablauf noch ungefähr eine halbe Sekunde auf null stehen bleibt.

Docu.: Tatsächlich erweist sich meine Einschätzung als falsch. Nach Ablauf der Zeit wird sofort zum Menü zurückgeschaltet, wodurch es mir nicht mehr möglich ist, ein weiteres Target zu zerstören. Bis zur letzten Sekunde konnte ich jedoch alle Funktionen erfolgreich testen und ihre Funktionstüchtigkeit dokumentieren.

Test Nr. 5

Pred.: Im letzten Test möchte ich den behobenen Hintergrundmusik-Bug überprüfen. Die Musik sollte nun ohne Unterbrechungen durchlaufen, unabhängig davon, wie oft ich auf die Targets klicke.

Docu.: Die Musik läuft nun durchgehend, ohne durch meine Klicks beeinflusst zu werden. Auch der Treffersound funktioniert weiterhin wie vorgesehen.