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

        // TODO (Person B): US 5 – Beräkna mediantemperatur (använd Array.Copy & Array.Sort)
        // TODO (Person B): US 6 – Sortera stigande/fallande med bibehållet dagnummer
        // TODO (Person B): US 7 – Filtrera dagar över angivet tröskelvärde
        // TODO (Person B): US 8 – Visa specifik dag + dag före och efter (hantera 1 och 31 maj)
        // TODO (Person B): US 9 – Hitta vanligast förekommande temperatur (visa alla vid delad plats)
    }
}