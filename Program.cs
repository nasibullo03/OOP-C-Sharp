using System;
using System.Collections.Generic;

namespace OOP_in_C_
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PDF> documents = new List<PDF>();

            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            documents.Add(new PDF
            {
                Name = "Идиот или гений?",
                Author = "Мелани Митчелл",
                Theme = "Нейронные сети",
                Keywords = new[] { "Нейронные сети", "Искусственный интеллект" },
                Path = "https://u.to/hkP_Gw",
                DateOfCreation = "2022",
                DateOfChange = "",
                Password = "",
                Size = ""
            });

            documents.Add(new PDF
            {
                Name = "C# 9.0. Карманный справочник",
                Author = "Джозеф Албахари, Бен Албахари",
                Theme = "C# 9.0. Карманный справочник",
                Keywords = new[] { "C#" },
                Path = "https://u.to/eVoCHA",
                DateOfCreation = "2021",
                DateOfChange = "",
                Password = "",
                Size = "1 Mb"
            });

            documents.Add(new PDF
            {
                Name = "C# 7.0. Карманный справочник",
                Author = "Джозеф Албахари, Бен Албахари",
                Theme = "C# 7.0. Карманный справочник",
                Keywords = new[] { "C#" },
                Path = "https://u.to/9GACHA",
                DateOfCreation = "2017",
                DateOfChange = "",
                Password = "",
                Size = "10 Mb"
            });

            foreach (PDF doc in documents)
            {
                doc.PrintValues();
                Console.WriteLine();
            }

            if (!Console.IsInputRedirected)
            {
                Console.ReadKey();
            }
        }
    }
}
