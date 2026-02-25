using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class Account
    {
        private decimal _balance;
        private readonly object _lockObject = new object();

        public Account(decimal initialBalance)
        {
            if (initialBalance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным");

            _balance = initialBalance;
        }
        public decimal Balance
        {
            get
            {
                lock (_lockObject)
                {
                    return _balance;
                }
            }
        }
        public void Credit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной");

            lock (_lockObject)
            {
                _balance += amount;
            }
        }
        public bool Debit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма списания должна быть положительной");

            lock (_lockObject)
            {
                if (_balance >= amount)
                {
                    _balance -= amount;
                    return true;
                }

                return false;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var account = new Account(1000);
            var threads = new Thread[10];
            var random = new Random();

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 100; j++)
                    {
                        if (random.Next(2) == 0)
                        {
                            account.Credit(100);
                            Console.WriteLine($"Пополнение. Баланс: {account.Balance}");
                        }
                        else
                        {
                            bool success = account.Debit(50);
                            Console.WriteLine($"Списание {(success ? "успешно" : "отклонено")}. Баланс: {account.Balance}");
                        }

                        Thread.Sleep(10); 
                    }
                });

                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            Console.WriteLine($"Итоговый баланс: {account.Balance}");
        }
    }
}
