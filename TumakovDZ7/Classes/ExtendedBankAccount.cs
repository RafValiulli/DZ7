using System;
using TumakovDZ7.Enums;

namespace TumakovDZ7.Classes
{
    class ExtendedBankAccount : BankAccount
    {
        public ExtendedBankAccount(decimal initialBalance, AccountType accountType) : base(initialBalance, accountType) { }
        // Проверяем остаток перед снятием средств
        public bool TryWithdraw(decimal amount)
        {
            if (this.Withdraw(amount))
            {
                Console.WriteLine($"Снята сумма {amount}. Новый баланс: {this.GetInfo()}");
                return true;
            }
            else
            {
                Console.WriteLine("Ошибка: недостаточно средств");
                return false;
            }
        }
        // Просто добавляем средства на счёт
        public void AddFunds(decimal amount)
        {
            this.Deposit(amount);
            Console.WriteLine($"Пополнено на {amount}. Новый баланс: {this.GetInfo()}");
        }
    }
}
