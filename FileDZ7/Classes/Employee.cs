using System;
using System.Collections.Generic;

namespace FileDZ7.Classes
{
    public class Employee
    {
        public string Name { get; }
        public string Role { get; }  // Роль: "Head", "Deputy", "SectorHead", "Developer", "SystemAdmin"
        public List<Employee> Subordinates { get; } = new List<Employee>();
        public Employee Manager { get; set; }  // Прямой руководитель

        public Employee(string name, string role)
        {
            Name = name;
            Role = role;
        }
        public bool CanReceiveTask(Task task)
        {
            // Задачу можно взять, только если её даёт прямой руководитель
            if (task.Assigner != Manager)
            {
                return false;
            }

            switch (task.Type)
            {
                case "Management":
                    return Role == "SectorHead"|| Role == "Head";
                case "Developers":
                    return Role == "Developer" || Role == "SectorHead" || Role == "Head" || Role == "Deputy";
                case "SystemAdmin":
                    return Role == "SystemAdmin" || Role == "SectorHead" || Role == "Head" || Role == "Deputy";
                default:
                    return false;
            }
        }
        // Назначение задачи
        public void AssignTask(Task task)
        {
            Console.WriteLine($"{task.Assigner.Name} даёт задачу \"{task.Description}\" {Name}");

            if (CanReceiveTask(task))
            {
                Console.WriteLine($"{Name} берёт задачу");
            }
            else
            {
                Console.WriteLine($"{Name} не берёт задачу");
            }
        }
    }
}
