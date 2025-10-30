using System;

namespace TumakovDZ7.Classes
{
    class Song
    {
        public string name;   // название песни
        public string author;  // автор песни
        public Song prev;       // связь с предыдущей песней в списке
        // Метод для заполнения поля name
        public void SetName(string name)
        {
            this.name = name;
        }
        // Метод для заполнения поля author
        public void SetAuthor(string author)
        {
            this.author = author;
        }
        // Метод для заполнения поля prev
        public void SetPrev(Song prev)
        {
            this.prev = prev;
        }
        // Метод для вывода названия песни и её исполнителя
        public void PrintInfo()
        {
            Console.WriteLine($"Название: {name}, Автор: {author}");
        }
        // Метод, возвращающий название + исполнитель
        public string Title()
        {
            return $"{name} — {author}";
        }
        // Метод Equals для сравнения двух песен
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Song other = (Song)obj;
            return this.name == other.name && this.author == other.author;
        }
    }
}
