# Reflektion: Labb 2, Disas temperaturanalys (Labbgrupp 12)

## Gemensam reflektion: Datastruktur och arrayens begränsningar
* **Varför vi valde en array (`int[]` med 31 platser):** Eftersom maj alltid har 31 dagar tyckte vi att en vanlig endimensionell array (`int[] _temp = new int[31]`) passade bra. Det blir enkelt att hålla koll på datumen när index `0` till `30` motsvarar `1` till `31` maj, och det går snabbt att hämta ut en specifik dag direkt via index.
* **Begränsningar med fast storlek:** Den största nackdelen vi märkte med en array är att storleken är låst när den väl har skapats. Om Disa i efterhand skulle vilja lägga till fler dagar går det inte bara att fylla på i samma array, utan då måste man skapa en helt ny, större array och kopiera över alla gamla värden manuellt.
* **Om programmet ska hantera flera månader:** Skulle programmet byggas ut för att spara flera månader eller hela år (där månaderna dessutom har olika många dagar, som 28, 30 eller 31) blir en fast endimensionell array ganska klumpig och svår att jobba med.
* **Bättre alternativ i större system:** Om vi hade byggt vidare på programmet för flera månader eller löpande mätdata hade en dynamisk samling som `List<int>` varit mycket smidigare, eftersom den kan växa och krympa automatiskt. För att hålla isär olika månader hade man också kunnat kombinera det med till exempel en `Dictionary<string, List<int>>` eller skapa en egen klass för varje dag eller månad.

---

## Asos delar (US 1 till 4)
* *(Fylls i av Aso)*

---

## Abshirs delar (US 5 till 9)
* **US 5, Mediantemperatur (`CalculateMedian`):** Eftersom vi inte får använda `System.Linq` och inte vill förstöra den kronologiska ordningen i `_temp` (som behövs i bland annat US 1 och US 8), kopierade jag först över datan till en tillfällig array med `Array.Copy`. Sedan sorterade jag kopian med `Array.Sort` och plockade ut mittvärdet på index `15` (eftersom `31 / 2 = 15`).
* **US 6, Sortera stigande och fallande (`SortAndDisplayTemperatures`):** Utmaningen här var att sortera temperaturerna utan LINQ och samtidigt behålla kopplingen till rätt dag i maj. Jag löste det genom att skapa två parallella kopior (`tempCopy` och `days`) och köra `Array.Sort(tempCopy, days)`, så att dagnumren flyttas med automatiskt när temperaturerna sorteras. Om användaren väljer fallande ordning vänder jag bara på båda med `Array.Reverse`.
* **US 7, Filtrera dagar över tröskelvärde (`FilterDaysAboveThreshold`):** Här använde jag `int.TryParse` för att programmet inte ska krascha om man råkar skriva in bokstäver i stället för en temperatur. Sedan loopar metoden igenom `_temp` med en vanlig `for`-loop och kollar vilka dagar som ligger över gränsen (`_temp[i] > threshold`), samt använder en `bool` för att kunna skriva ut ett meddelande om ingen dag matchade.
* **US 8, Sök specifik dag samt dag före och efter (`DisplaySpecificDayWithNeighbors`):** Här använder jag först `int.TryParse` tillsammans med en intervallkontroll (`day < 1 || day > _temp.Length`) så att programmet inte kraschar vid ogiltig inmatning. Sedan räknas dagnumret om till rätt index (`day - 1`), och jag kontrollerar gränsfallen `day == 1` och `day == 31` med `if`-satser innan jag läser `index - 1` respektive `index + 1` för att undvika `IndexOutOfRangeException`.
* **US 9, Vanligast förekommande temperatur (`DisplayMostFrequentTemperature`):** Eftersom vi inte använder LINQ löste jag frekvensräkningen med nästlade `for`-loopar och en parallell array (`frequencies`) som sparar hur många gånger varje temperatur dyker upp. Om den högsta frekvensen är `1` skrivs ett meddelande ut om att ingen temperatur upprepades. Vid delad förstaplats gör jag en extra kontroll bakåt i loopen (`k < i`) så att varje vinnande temperatur skrivs ut exakt en gång även om flera temperaturer delar på maxantalet.