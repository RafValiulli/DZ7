namespace FileDZ7.Classes
{
    public class Task
    {
        public Employee Assigner { get; } // Кто назначил задачу
        public string Description { get; } // Описание задачи
        public string Type { get; } // Тип задачи: "Management", "Developers", "SystemAdmin"
        public Employee Receiver { get; } // Кому назначена задача

        public Task(Employee assigner, string description, string type, Employee receiver)
        {
            Assigner = assigner;
            Description = description;
            Type = type;
            Receiver = receiver;
        }
    }
}
