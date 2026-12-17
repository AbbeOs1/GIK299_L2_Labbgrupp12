using System;

namespace GIK299_L2_Labbgrupp12
{
    class Program
    {
        static void Main(string[] args)
        {
            MayWeatherData weatherData = new MayWeatherData();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("   DISAS TEMPERATURANALYS - MAJ MÅNAD");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Lista samtliga dagar och temperaturer");
                Console.WriteLine("2. Visa medeltemperatur");
                Console.WriteLine("3. Visa högsta temperatur");
                Console.WriteLine("4. Visa lägsta temperatur");
                Console.WriteLine("5. Visa mediantemperatur");
                Console.WriteLine("6. Sortera temperaturer (stigande/fallande)");
                Console.WriteLine("7. Filtrera dagar över tröskelvärde");
                Console.WriteLine("8. Sök specifik dag (inkl. dag före/efter)");
                Console.WriteLine("9. Visa vanligast förekommande temperatur");
                Console.WriteLine("0. Avsluta programmet");
                Console.Write("\nVälj ett alternativ (0-9): ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        // Här anropar jag metoden som listar alla dagar med temperaturer för maj månad.
                        weatherData.ListTemperatures();
                        break;

                    case "2":
                        // Anropar metoden och sparar det returnerade värdet i variabeln medelvärde.
                        double medelvärde = weatherData.CalculateAvgValTemp(); 
                        // Skriver ut medeltemperaturen för användaren.
                        Console.WriteLine("Medeltemperaturen i maj är: " + medelvärde + " °C"); 
                        break;

                    case "3":
                        
                        // Här anropar jag metoden som uppger dagarna med högst temperatur.
                        weatherData.FindHighestTemperature();
                        break;

                    case "4":
                        // Här anropar jag metoden som uppger dagen/dagarna med lägst temperatur.
                        weatherData.FindLowestTemperature();
                        break;
                    
                        // TODO (Abshir): US 5
                    case "5":
                        int median = weatherData.CalculateMedian();
                        break;
                    
                        // TODO (Abshir): US 6
                        case "6":
                            weatherData.SortAndDisplayTemperatures();
                            break;
                        
                        // TODO (Abshir): US 7
                        case "7":
                            weatherData.FilterDaysAboveThreshold();
                            break;
                        
                        // TODO (Abshir): US 8
                        case "8":
                            weatherData.DisplaySpecificDayWithNeighbors();
                            break;
                            
                        // TODO (Abshir): US 9
                        case "9":
                            weatherData.DisplayMostFrequentTemperature();
                            break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Avslutar programmet. Hejdå!");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val! Ange en siffra mellan 0 och 9.");
                        break;
                }
            }
        }
    }
}