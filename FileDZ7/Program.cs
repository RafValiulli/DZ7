using FileDZ7.Classes;

namespace FileDZ7
{
    class Program
    {
        static void Main()
        {
            // Генеральный директор
            var timur = new Employee("Тимур", "Head");

            // Финансовый директор и бухгалтерия
            var rashid = new Employee("Рашид", "Head");
            var lucas = new Employee("Лукас", "SectorHead");
            rashid.Subordinates.Add(lucas);
            lucas.Manager = rashid;

            // Директор по автоматизации и ИТ-отдел
            var ilham = new Employee("О Ильхам", "Head");
            var orkadiy = new Employee("Оркадий", "Head");
            var volodya = new Employee("Володя", "Deputy");
            ilham.Subordinates.Add(orkadiy);
            orkadiy.Subordinates.Add(volodya);
            volodya.Manager = orkadiy;
            orkadiy.Manager = ilham;

            // Сектор системщиков
            var ilshat = new Employee("Ильшат", "SectorHead");
            var ivanych = new Employee("Иваныч", "Deputy");
            var ilya = new Employee("Илья", "SystemAdmin");
            var vitya = new Employee("Витя", "SystemAdmin");
            var zhenya = new Employee("Женя", "SystemAdmin");
            ilshat.Subordinates.Add(ivanych);
            orkadiy.Subordinates.Add(ilshat);
            volodya.Subordinates.Add(ilshat);
            ivanych.Subordinates.AddRange(new[] { ilya, vitya, zhenya });
            ivanych.Manager = ilshat;
            ilya.Manager = ivanych;
            vitya.Manager = ivanych;
            zhenya.Manager = ivanych;
            ilshat.Manager = orkadiy;
            ilshat.Manager = volodya;

            // Сектор разработчиков
            var sergey = new Employee("Сергей", "SectorHead");
            var lyaysan = new Employee("Ляйсан", "Deputy");
            var marat = new Employee("Марат", "Developer");
            var dina = new Employee("Дина", "Developer");
            var ildar = new Employee("Ильдар", "Developer");
            var anton = new Employee("Антон", "Developer");
            sergey.Subordinates.Add(lyaysan);
            orkadiy.Subordinates.Add(sergey);
            volodya.Subordinates.Add(sergey);
            lyaysan.Subordinates.AddRange(new[] { marat, dina, ildar, anton });
            lyaysan.Manager = sergey;
            marat.Manager = lyaysan;
            dina.Manager = lyaysan;
            ildar.Manager = lyaysan;
            anton.Manager = lyaysan;
            sergey.Manager = orkadiy;
            sergey.Manager = volodya;

            // Добавляем руководителей в иерархию Тимура
            timur.Subordinates.AddRange(new[] { rashid, ilham });
            rashid.Manager = timur;
            ilham.Manager = timur;

            // Проверка
            Task task1 = new Task(timur, "Провести совещание по итогам квартала", "Management", orkadiy);
            task1.Receiver.AssignTask(task1);
            Task task2 = new Task(orkadiy, "Настроить сетевую инфраструктуру", "SystemAdmin", ilya);
            task2.Receiver.AssignTask(task2);
            Task task3 = new Task(lyaysan, "Исправить ошибки в коде", "SystemAdmin", dina);
            task3.Receiver.AssignTask(task3);
            Task task4 = new Task(volodya, "Сделать отчет", "Developers", sergey);
            task4.Receiver.AssignTask(task4);
            Task task5 = new Task(sergey, "Подготовить отчёт по разработке", "Developers", lyaysan);
            task5.Receiver.AssignTask(task5);
            Task task6 = new Task(rashid, "Подготовить финансовый отчёт", "Management", lucas);
            task6.Receiver.AssignTask(task6);
            Task task7 = new Task(timur, "Провести совещание по итогам квартала", "Management", rashid);
            task7.Receiver.AssignTask(task7);
        }
    }
}
