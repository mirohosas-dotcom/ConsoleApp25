
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace ConsoleApp25
{
    class Article
    {
        public string Title { get; set; }
        public int Characters { get; set; }
        public string Announcement { get; set; }

        public Article() { }

        public Article(string title, int characters, string announcement)
        {
            Title = title;
            Characters = characters;
            Announcement = announcement;
        }
    }

    class Magazine
    {
        public string Name { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Pages { get; set; }

        public List<Article> Articles { get; set; } = new List<Article>();

        public void Input()
        {
            Console.WriteLine("Введіть назву журналу:");
            Name = Console.ReadLine();

            Console.WriteLine("Введіть видавництво:");
            Publisher = Console.ReadLine();

            Console.WriteLine("Введіть дату випуску:");
            ReleaseDate = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Введіть кількість сторінок:");
            Pages = int.Parse(Console.ReadLine());

            Console.WriteLine("Введіть кількість статей:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("\nНазва статті:");
                string title = Console.ReadLine();

                Console.WriteLine("Кількість символів:");
                int characters = int.Parse(Console.ReadLine());

                Console.WriteLine("Анонс статті:");
                string announcement = Console.ReadLine();

                Articles.Add(new Article(title, characters, announcement));
            }
        }

        public void Show()
        {
            Console.WriteLine("\nНазва журналу: " + Name);
            Console.WriteLine("Видавництво: " + Publisher);
            Console.WriteLine("Дата випуску: " + ReleaseDate.ToShortDateString());
            Console.WriteLine("Кількість сторінок: " + Pages);

            Console.WriteLine("\nСписок статей:");

            foreach (Article article in Articles)
            {
                Console.WriteLine("\nНазва: " + article.Title);
                Console.WriteLine("Кількість символів: " + article.Characters);
                Console.WriteLine("Анонс: " + article.Announcement);
            }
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

            Console.WriteLine("\nЖурнал зі статтями збережено.");

            string loadedJson = File.ReadAllText("magazine.json");

            Magazine loadedMagazine =
                JsonSerializer.Deserialize<Magazine>(loadedJson);

            Console.WriteLine("\nЗавантажений журнал:");

            loadedMagazine.Show();
        }
    }
}
