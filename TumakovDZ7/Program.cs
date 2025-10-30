using System;
using System.Collections.Generic;
using System.IO;
using TumakovDZ7.Classes;
using TumakovDZ7.Enums;

namespace TumakovDZ7
{
    class Program
    {
        // Метод, переворачивающий строку
        public static string ReverseString(string stroka)
        {
            if (string.IsNullOrEmpty(stroka))
                return stroka;

            char[] chars = stroka.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
        // Метод для 8.4
        public static bool IsIFormattable(object obj)
        {
            // Проверка через оператор is
            if (obj is IFormattable)
            {
                Console.WriteLine("Объект реализует IFormattable (через is)");
                return true;
            }

            // Проверка через оператор as
            IFormattable formattable = obj as IFormattable;
            if (formattable != null)
            {
                Console.WriteLine("Объект реализует IFormattable (через as)");
                return true;
            }

            Console.WriteLine("Объект не реализует IFormattable");
            return false;
        }
        // Метод, выделяющий e‑mail из строки.
        public static void SearchMail(ref string s)
        {
            int index = s.IndexOf('#');
            if (index != -1 && index < s.Length - 1)
            {
                s = s.Substring(index + 1).Trim();
            }
            else
            {
                s = string.Empty;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Тест метода упражнение 8.1");
            var account1 = new BankAccount(10000, AccountType.Saving);
            var account2 = new BankAccount(5000, AccountType.Current);
            account1.Transfer(account2, 2000);
            account1.Transfer(account2, 12000);
            Console.WriteLine("\n");

            Console.WriteLine("Упражнение 8.2");
            Console.Write("Введите строку:\n");
            string stroka1 = Console.ReadLine();
            Console.WriteLine($"Перевёрнутая строка:\n{ReverseString(stroka1)}");
            Console.WriteLine("\n");

            Console.WriteLine("Упражнение 8.3");
            Console.Write("Введите имя файла:\n");
            string filename = Console.ReadLine();
            if (!File.Exists(filename))
            {
                Console.WriteLine("Файл не найден!");
            }
            try
            {
                string content = File.ReadAllText(filename);
                string upperContent = content.ToUpper();
                File.WriteAllText("output.txt", upperContent);
                Console.WriteLine("Файл успешно обработан. Результат в output.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с файлом: {ex.Message}");
            }
            Console.WriteLine("\n");

            Console.WriteLine("Упражнение 8.4");
            int number = 42;
            string text = "Hello";
            DateTime date = DateTime.Now;
            double pi = 3.141;
            IsIFormattable(number); // true
            IsIFormattable(text); // false
            IsIFormattable(date); // true  
            IsIFormattable(pi); // true
            Console.WriteLine("\n");

            Console.WriteLine("Домашнее задание 8.1");
            Console.Write("Введите имя файла:\n");
            string inputFile = Console.ReadLine();
            try
            {
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine($"Файл {inputFile} не найден!");
                }
                string[] lines = File.ReadAllLines(inputFile);
                // Список для хранения e‑mail адресов
                var emails = new System.Collections.Generic.List<string>();
                foreach (string line in lines)
                {
                    string tempLine = line;  // Временная копия строки
                    SearchMail(ref tempLine);
                    // Если после обработки строка не пустая — добавляем в список
                    if (!string.IsNullOrEmpty(tempLine))
                    {
                        emails.Add(tempLine);
                    }
                }
                // Записываем все e‑mail в выходной файл
                File.WriteAllLines("outputFile.txt", emails);
                Console.WriteLine("Список e-mail успешно сформирован и сохранён в файл outputFile.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Произошла ошибка при работе с файлом: " + ex.Message);
            }
            Console.WriteLine("\n");

            Console.WriteLine("Домашнее задание 8.2");
            List<Song> songs = new List<Song>();
            Song song1 = new Song();
            song1.SetName("Bohemian Rhapsody");
            song1.SetAuthor("Queen");
            Song song2 = new Song();
            song2.SetName("El Problema");
            song2.SetAuthor("Morgenshtern & Тимати");
            Song song3 = new Song();
            song3.SetName("Earth Walker 100");
            song3.SetAuthor("FRIENDLY THUG 52 NGG");
            Song song4 = new Song();
            song4.SetName("Вишнёвая Семёрка");
            song4.SetAuthor("Karen Sarkisyan");
            // Добавляем песни в список
            songs.Add(song1);
            songs.Add(song2);
            songs.Add(song3);
            songs.Add(song4);
            // Выводим информацию о каждой песне в цикле
            Console.WriteLine("Список песен:");
            foreach (Song song in songs)
            {
                song.PrintInfo();
            }
            // Сравниваем первую и вторую песню в списке
            Console.WriteLine("\nСравнение первой и второй песни:");
            if (song1.Equals(song2))
            {
                Console.WriteLine("Песни идентичны.");
            }
            else
            {
                Console.WriteLine("Песни различаются.");
            }
            Console.WriteLine("\n");
        }
    }
}
