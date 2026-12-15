using System;

namespace GIK299_L2_Labbgrupp12
{
    public class MayWeatherData
    {
        // Privat fält med 31 platser (index 0–30 motsvarar 1–31 maj)
        private int[] _temp = new int[31];

        // Konstruktor som fyller arrayen direkt när objektet skapas i Main
        public MayWeatherData()
        {
            // Motivering: Vi genererar slumpmässiga heltal mellan 0 och 30 grader med Random
            // för att snabbt få realistiska och varierande majtemperaturer (inklusive dubbletter
            // som testar gränsfallen i US 3, 4 och 9) utan manuell inmatning.
            Random random = new Random();

            for (int i = 0; i < _temp.Length; i++)
            {
                _temp[i] = random.Next(0, 31); // 31 är exkluderat, ger 0–30
            }
        }

        // ==========================================
        // Aso: Metoder för User Story 1–4
        // ==========================================

        // TODO (Person A): US 1 – Lista samtliga dagar
        // TODO (Person A): US 2 – Beräkna medeltemperatur (glöm inte (double)sum / _temp.Length)
        // TODO (Person A): US 3 – Hitta högsta temperatur (visa alla dagar vid delad maxtemp)
        // TODO (Person A): US 4 – Hitta lägsta temperatur (visa alla dagar vid delad mintemp)


        // ==========================================
        // Abshir: Metoder för User Story 5–9
        // ==========================================

        // US 5 – Beräknar och returnerar mediantemperaturen utan att ändra originalarrayen
        public int CalculateMedian()
        {
            // 1. Skapa en ny tom array med samma längd som _temp (31 platser)
            int[] tempCopy = new int[_temp.Length];

            // 2. Kopiera över alla värden från _temp till tempCopy
            Array.Copy(_temp, tempCopy, _temp.Length);

            // 3. Sortera kopian i stigande ordning (från lägsta till högsta temperatur)
            Array.Sort(tempCopy);

            // 4. Hämta det mittersta värdet (31 / 2 = 15, vilket är det 16:e elementet)
            int median = tempCopy[tempCopy.Length / 2];

            return median;
        }
        
        // US 6 – Sorterar och visar temperaturerna stigande eller fallande med bibehållet dagnummer
        public void SortAndDisplayTemperatures()
        {
            Console.WriteLine("Välj sorteringsordning:");
            Console.WriteLine("1. Stigande (lägsta temperatur först)");
            Console.WriteLine("2. Fallande (högsta temperatur först)");
            Console.Write("Ditt val (1 eller 2): ");
            string choice = Console.ReadLine();

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Ogiltigt val. Ange 1 för stigande eller 2 för fallande.");
                return;
            }

            // 1. Skapa två parallella arrayer så att originalet _temp inte ändras
            int[] tempCopy = new int[_temp.Length];
            int[] days = new int[_temp.Length];

            Array.Copy(_temp, tempCopy, _temp.Length);

            for (int i = 0; i < days.Length; i++)
            {
                days[i] = i + 1; // Dag 1 till 31
            }

            // 2. Sortera temperaturerna stigande och låt dagnumren följa med automatiskt
            Array.Sort(tempCopy, days);

            // 3. Om användaren valde fallande (2), vänd på båda arrayerna
            if (choice == "2")
            {
                Array.Reverse(tempCopy);
                Array.Reverse(days);
                Console.WriteLine("\n--- Temperaturer sorterade i fallande ordning ---");
            }
            else
            {
                Console.WriteLine("\n--- Temperaturer sorterade i stigande ordning ---");
            }

            // 4. Skriv ut resultatet med rätt dagnummer bredvid varje temperatur
            for (int i = 0; i < tempCopy.Length; i++)
            {
                Console.WriteLine($"{days[i]} maj: {tempCopy[i]} °C");
            }
        }
        // US 7: Filtrerar och visar alla dagar med temperatur över angivet tröskelvärde
        public void FilterDaysAboveThreshold()
        {
            Console.Write("Ange lägsta temperaturgräns (°C): ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int threshold))
            {
                Console.WriteLine("Ogiltig inmatning. Ange ett heltal.");
                return;
            }

            Console.WriteLine($"\n--- Dagar i maj med temperatur över {threshold} °C ---");
            bool foundAny = false;

            for (int i = 0; i < _temp.Length; i++)
            {
                if (_temp[i] > threshold)
                {
                    Console.WriteLine($"{i + 1} maj: {_temp[i]} °C");
                    foundAny = true;
                }
            }

            if (!foundAny)
            {
                Console.WriteLine($"Inga dagar i maj hade en temperatur över {threshold} °C.");
            }
        }
        // TODO (Person B): US 8 – Visa specifik dag + dag före och efter (hantera 1 och 31 maj)
        
        
        // TODO (Person B): US 9 – Hitta vanligast förekommande temperatur (visa alla vid delad plats)
    }
}