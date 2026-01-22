using System;
using System.Collections.Generic;

namespace OffshoreJSA
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   OFFSHORE JSA MONITORING SYSTEM");
            Console.WriteLine("   Powered by : DeepSeek.AI ");
            Console.WriteLine("   by : Samuel Hasiholan Omega, S. Tr. T. ");
            Console.WriteLine("========================================");

            var system = new SimpleOffshoreSystem();
            system.Run();
        }
    }

    public class SimpleOffshoreSystem
    {
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                Console.WriteLine("1. View JSA");
                Console.WriteLine("2. Check Worker Status");
                Console.WriteLine("3. View Sensors");
                Console.WriteLine("4. Exit");
                Console.Write("Select: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewJSA();
                        break;
                    case "2":
                        CheckWorkers();
                        break;
                    case "3":
                        ViewSensors();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        void ViewJSA()
        {
            Console.WriteLine("\n=== JSA LIST ===");
            Console.WriteLine("1. Welding on Deck - HIGH RISK");
            Console.WriteLine("2. Electrical Work - MEDIUM RISK");
            Console.WriteLine("3. Crane Operation - HIGH RISK");
        }

        void CheckWorkers()
        {
            Console.WriteLine("\n=== WORKER STATUS ===");
            Console.WriteLine("Budi Santoso: PRESENT");
            Console.WriteLine("Agus Wijaya: PRESENT");
            Console.WriteLine("Siti Nurhaliza: ABSENT");
            Console.WriteLine("Ahmad Fauzi: PRESENT");
        }

        void ViewSensors()
        {
            Console.WriteLine("\n=== SENSOR DATA ===");
            Console.WriteLine("H2S Gas: 2.5 ppm (NORMAL)");
            Console.WriteLine("CO Gas: 15.0 ppm (NORMAL)");
            Console.WriteLine("Wind Speed: 12.5 m/s (HIGH)");
            Console.WriteLine("Temperature: 32°C (NORMAL)");

            Console.WriteLine("\n⚠️ ALERT: High wind speed detected!");
        }
    }
}