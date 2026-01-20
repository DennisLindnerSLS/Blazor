Blazor-Komponente für ein DataGrid (`OrderDTO`)

### Ausgangssituation

Ein Kunde wünscht sich, dass Sendungen übersichtlich auf unserer Blazor-Webseite dargestellt werden.  
Lege dafür eine wiederverwendbare Komponente an, die eine Liste von `OrderDTO`-Objekten in einem DataGrid visualisiert.

- Das verwendete Modell ist `OrderDTO` (siehe unten).
- Es **müssen nicht alle Felder** des Modells angezeigt werden – Du entscheidest selbst, welche Spalten für ein typisches Logistik-Grid sinnvoll und nutzerfreundlich sind.

---

### Anforderungen

- **Responsives Design:**  
  Das Grid soll auf Desktop- und Mobilgeräten übersichtlich funktionieren. Wie du das umsetzt (z.B. Tabelle, Cards, versteckte Spalten, horizontales Scrollen etc.), ist deine Entscheidung.
- **Kapselung & Wiederverwendbarkeit:**  
  Die Komponente muss gekapselt und wiederverwendbar sein und soll per Parameter in beliebige Seiten eingebunden werden können.
- **Lokalisierung:**  
  Spaltenüberschriften und Hinweise/Fehlermeldungen sollen mindestens auf Deutsch und Englisch einstellbar sein.
- **Validierung:**  
  Mindestens ein Feld soll eine ungültige Eingabe (z.B. leeres Pflichtfeld `DocumentID` oder ungültiges Datum) für die Nutzer klar erkennbar machen.
- **Kurze Dokumentation:**  
  Beschreibe kurz (z.B. in einer ReadMe oder als Kommentar), wie die Komponente eingebunden und genutzt wird und wie Lokalisierung und Wiederverwendung gelöst sind.

---

### Bonus-Aufgaben

1. **Generisches Grid (Schwierigkeitsgrad: Hoch):**  
   Baue die Komponente so, dass sie nicht nur mit `OrderDTO`, sondern auch mit anderen Datenmodellen nutzbar ist (z.B. via Generics und flexibler Spaltendefinition).
2. **Such- und Filterfunktion (Mittel):**  
   Ermögliche das Durchsuchen oder Filtern der dargestellten Daten (z.B. nach `DocumentID` oder Zeitbereich).
3. **Paginierung (Mittel):**  
   Implementiere eine Blätterfunktion für bessere Übersicht bei langen Listen.
4. **Exportfunktion (Hoch):**  
   Ermögliche den Export der dargestellten Daten, z.B. als CSV oder Excel-Datei.
5. **Dynamisches Ein-/Ausblenden von Spalten durch den Benutzer (Hoch):**  
   Der Benutzer kann selbst bestimmen, welche Spalten angezeigt werden.

---

### Hinweise zum Test

- Ziel des Tests ist es, deine Herangehensweise und deine Kenntnisse im Umgang mit Blazor-Komponenten einschätzen zu können.  
- Die Aufgabe dient der Einordnung und nicht dem „Bestehen“ oder „Durchfallen“.

---


**Viel Spaß!**