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
            /* Motivering: Vi genererar slumpmässiga heltal mellan 0 och 30 grader med Random
            för att snabbt få realistiska och varierande majtemperaturer (inklusive dubbletter
            som testars i US 3, 4 och 9) utan manuell inmatning. */
            Random random = new Random();

            for (int i = 0; i < _temp.Length; i++)
            {
                _temp[i] = random.Next(0, 31); // 31 är exkluderat, ger 0–30
            }
        }

        // ---------------------------------
        // Aso: Metoder för User Story 1–4 
        // ---------------------------------

        // User story 1. Här listas samtliga dagar
        public void ListTemperatures() // Jag använde mig av en public för att kunna anropa metoden utanför klassen och en void för att den inte behöver returnera ett värde.
        {
            for (int i = 0; i < _temp.Length; i++) // Använder en for-loop för att kunna komma åt varje temperatur via index och visa motsvarande dagnummer.
            {
                Console.WriteLine((i + 1) + " maj: " + _temp[i] + " °C"); 
            }
        }
        // User story 2. Beräkna medeltemperaturen.
        // Använder public för att metoden ska kunna anropas utanför klassen och double eftersom medeltemperaturen kan innehålla decimaler.
        public double CalculateAvgValTemp()
        {
            // Skapar en variabel med startvärdet 0 för att lagra summan.
            int summa = 0;
            /* Valde foreach eftersom jag endast behöver temperaturernas värden
            och inte deras index. */
            foreach (int temp in _temp)
            { 
                // Adderar varje temperatur till den tidigare summan.
                summa = summa + temp;
            }
            /* Omvandlar summa till double för att inte förlora decimalerna vid divisionen.
            Returnerar sedan det beräknade medelvärdet. */
            return (double)summa / _temp.Length;
        }
        // User story 3. Hitta den eller de dagar med högst temperatur
        /* Använder public för att metoden ska kunna anropas utanför klassen
         och void eftersom metoden skriver ut resultatet utan att returnera ett värde. */
        public void FindHighestTemperature()
        {
            // Använder första dagens temperatur som startvärde.
            int HighestTemp = _temp[0];
            // Använder foreach eftersom jag endast behöver temperaturernas värden.
            foreach (int temp in _temp)
            {
                // Kontrollerar om temperaturen är högre än den tidigare högsta temperaturen.
                if (temp > HighestTemp)
                {
                    // Uppdaterar HighestTemp med den nya högsta temperaturen.
                    HighestTemp = temp;
                }
            }
            // Använder en for-loop för att få tillgång till både index och temperatur.
            for (int i = 0; i < _temp.Length; i++)
            {
                // Kontrollerar vilka dagar som har den högsta temperaturen.
                if (_temp[i] == HighestTemp)
                {
                    // Här Skriver jag ut dagnummer, temperatur och adderar 1 eftersom index börjar på 0.
                    Console.WriteLine((i + 1) + " maj: " + HighestTemp + " °C");
                }
            }
        }
        //User story 4. Hitta den dag med lägst temperatur
        /* Använder public för att metoden ska kunna anropas utanför klassen
         och void eftersom metoden skriver ut resultatet utan att returnera ett värde. */
        public void FindLowestTemperature()
        {
            // Använder första dagens temperatur som startvärde.
            int LowestTemp = _temp[0];
            // Använder foreach eftersom jag endast behöver temperaturernas värden.
            foreach (int temp in _temp)
            {
                // Kontrollerar om temperaturen är lägre än den tidigare lägsta temperaturen.
                if (temp < LowestTemp)
                {
                    // Uppdaterar LowestTemp med den nya lägsta temperaturen.
                    LowestTemp = temp;
                }
            }
            // Använder en for-loop för att få tillgång till både index och temperatur.
            for (int i = 0; i < _temp.Length; i++)
            {
                // Kontrollerar vilka dagar som har den lägsta temperaturen.
                if (_temp[i] == LowestTemp)
                {
                    // Här Skriver jag ut dagnummer, temperatur och adderar 1 eftersom index börjar på 0.
                    Console.WriteLine((i + 1) + " maj: " + LowestTemp + " °C");
                }
            }
        }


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
        
        // US 8: Visar temperaturen för en vald dag samt dagen före och dagen efter
        public void DisplaySpecificDayWithNeighbors()
        {
            int day = 0;
            bool validDay = false;

            while (!validDay)
            {
                Console.Write("Ange vilken dag i maj du vill söka efter (1-31): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out day) && day >= 1 && day <= _temp.Length)
                {
                    validDay = true;
                }
                else
                {
                    Console.WriteLine("Ogiltig inmatning. Ange ett heltal mellan 1 och 31.");
                }
            }

            int index = day - 1; // Konverterar dagnummer (1-31) till arrayindex (0-30)

            Console.WriteLine($"\n--- Temperaturinformation för {day} maj ---");

            // Kontrollera gränsfallet 1 maj (ingen dag före)
            if (day == 1)
            {
                Console.WriteLine("Dag före: Det finns ingen dag före 1 maj i denna mätperiod.");
            }
            else
            {
                Console.WriteLine($"Dag före ({day - 1} maj): {_temp[index - 1]} °C");
            }

            // Vald dag
            Console.WriteLine($"Vald dag ({day} maj): {_temp[index]} °C");

            // Kontrollera gränsfallet 31 maj (ingen dag efter)
            if (day == _temp.Length)
            {
                Console.WriteLine("Dag efter: Det finns ingen dag efter 31 maj i denna mätperiod.");
            }
            else
            {
                Console.WriteLine($"Dag efter ({day + 1} maj): {_temp[index + 1]} °C");
            }
        }
        
        // US 9: Hittar och visar den eller de temperaturer som förekommer flest gånger i maj
        public void DisplayMostFrequentTemperature()
        {
            int[] frequencies = new int[_temp.Length];
            int maxCount = 0;

            // 1. Räkna frekvensen för varje plats i arrayen
            for (int i = 0; i < _temp.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < _temp.Length; j++)
                {
                    if (_temp[j] == _temp[i])
                    {
                        count++;
                    }
                }

                frequencies[i] = count;

                if (count > maxCount)
                {
                    maxCount = count;
                }
            }

            Console.WriteLine("\n--- Vanligast förekommande temperatur i maj ---");

            // 2. Gränsfall: Ingen temperatur förekommer mer än en gång
            if (maxCount <= 1)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång under månaden.");
                return;
            }

            // 3. Samla och skriv ut samtliga temperaturer som uppnår maxCount (utan dubbletter i utskriften)
            Console.WriteLine($"Högsta antal förekomster: {maxCount} dagar");
            Console.Write("Vanligaste temperatur(er): ");

            bool firstPrinted = true;
            for (int i = 0; i < _temp.Length; i++)
            {
                if (frequencies[i] == maxCount)
                {
                    // Kontrollera om vi redan har skrivit ut just denna temperatur tidigare i loopen
                    bool alreadyPrinted = false;
                    for (int k = 0; k < i; k++)
                    {
                        if (_temp[k] == _temp[i])
                        {
                            alreadyPrinted = true;
                            break;
                        }
                    }

                    if (!alreadyPrinted)
                    {
                        if (!firstPrinted)
                        {
                            Console.Write(", ");
                        }
                        Console.Write($"{_temp[i]} °C");
                        firstPrinted = false;
                    }
                }
            }
            Console.WriteLine();
        }
        
    }
}