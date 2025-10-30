using System;
using TumakovDZ7.Enums;

namespace TumakovDZ7.Classes
{
    class BankAccount
    {
        private long accountNumber;
        private decimal balance;
        private AccountType type;
        // Статический счетчик номеров счетов
        private static long nextAccountNumber = 1000;
        public BankAccount(decimal initialBalance, AccountType accountType)
        {
            this.accountNumber = GenerateUniqueAccountNumber();
            this.balance = initialBalance;
            this.type = accountType;
        }
        // Автоматически генерируем новый уникальный номер счёта
        private long GenerateUniqueAccountNumber()
        {
            return nextAccountNumber++;
        }
        // Методы для чтения и изменения баланса
        public void Deposit(decimal amount)
        {
            if (amount > 0)
                balance += amount;
        }
        public bool Withdraw(decimal amount)
        {
            if (balance >= amount && amount > 0)
            {
                balance -= amount;
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств.");
                return false;
            }
        }
        // Геттеры для отображения закрытых полей
        public string GetInfo()
        {
            return $"Номер счёта: {accountNumber}, Баланс: {balance}, Тип счёта: {type}";
        }
        // НОВЫЙ МЕТОД ПЕРЕВОДОВ
        public bool Transfer(BankAccount targetAccount, decimal amount)
        {
            // Проверяем корректность параметров
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка: целевой счёт не указан.");
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: сумма перевода должна быть положительной.");
                return false;
            }

            // Проверяем, достаточно ли средств на текущем счёте
            if (this.balance < amount)
            {
                Console.WriteLine("Ошибка: недостаточно средств для перевода.");
                return false;
            }
            // Выполняем перевод: снимаем с текущего счёта, зачисляем на целевой
            this.balance -= amount;
            targetAccount.balance += amount;

            Console.WriteLine($"Перевод успешно выполнен. Сумма: {amount}");
            Console.WriteLine($"Текущий счёт ({this.accountNumber}): баланс {this.balance}");
            Console.WriteLine($"Целевой счёт ({targetAccount.accountNumber}): баланс {targetAccount.balance}");

            return true;
        }
    }
}