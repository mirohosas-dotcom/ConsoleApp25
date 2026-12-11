
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace ConsoleApp25
{
    class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Fraction() { }

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public override string ToString()
        {
            return Numerator + "/" + Denominator;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Fraction> fractions = new List<Fraction>();

            Console.WriteLine("Введіть кількість дробів:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Введіть чисельник:");
                int numerator = int.Parse(Console.ReadLine());

                Console.WriteLine("Введіть знаменник:");
                int denominator = int.Parse(Console.ReadLine());

                while (denominator == 0)
                {
                    Console.WriteLine("Знаменник не може бути 0. Введіть ще раз:");
                    denominator = int.Parse(Console.ReadLine());
                }

                fractions.Add(new Fraction(numerator, denominator));
            }

            string json = JsonSerializer.Serialize(fractions,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText("fractions.json", json);

            Console.WriteLine("\nДроби збережено у файл.");

            string loadedJson = File.ReadAllText("fractions.json");

            List<Fraction> loadedFractions =
                JsonSerializer.Deserialize<List<Fraction>>(loadedJson);

            Console.WriteLine("\nЗавантажені дроби:");

            foreach (Fraction f in loadedFractions)
            {
                Console.WriteLine(f);
            }
        }
    }
}
