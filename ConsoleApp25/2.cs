
using System;
using System.IO;
using System.Text.Json;
namespace ConsoleApp25
{
    class Magazine
    {
        public string Name { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Pages { get; set; }

        public void Input()
        {
            Console.WriteLine("Введіть назву журналу:");
            Name = Console.ReadLine();

            Console.WriteLine("Введіть назву видавництва:");
            Publisher = Console.ReadLine();

            Console.WriteLine("Введіть дату випуску:");
            ReleaseDate = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Введіть кількість сторінок:");
            Pages = int.Parse(Console.ReadLine());
        }

        public void Show()
        {
            Console.WriteLine("\nІнформація про журнал:");
            Console.WriteLine("Назва: " + Name);
            Console.WriteLine("Видавництво: " + Publisher);
            Console.WriteLine("Дата випуску: " + ReleaseDate.ToShortDateString());
            Console.WriteLine("Кількість сторінок: " + Pages);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Magazine magazine = new Magazine();

            magazine.Input();

            magazine.Show();

            string json = JsonSerializer.Serialize(magazine,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText("magazine.json", json);

            Console.WriteLine("\nЖурнал збережено у файл.");

            string loadedJson = File.ReadAllText("magazine.json");

            Magazine loadedMagazine =
                JsonSerializer.Deserialize<Magazine>(loadedJson);

            Console.WriteLine("\nЗавантажений журнал:");

            loadedMagazine.Show();
        }
    }
}
