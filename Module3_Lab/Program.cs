using System;
using System.Collections.Generic;
namespace DesignPrinciplesDemo
{
    // ======== SRP ========
    public class Item
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }
    public class Invoice
    {
        public int Id { get; set; }
        public List<Item> Items { get; set; }
        public double TaxRate { get; set; }
    }
    public class InvoiceCalculator
    {
        public double CalculateTotal(Invoice invoice)
        {
            double subTotal = 0;
            foreach (var item in invoice.Items)
            {
                subTotal += item.Price;
            }
            return subTotal + (subTotal * invoice.TaxRate);
        }
    }
    public class InvoiceRepository
    {
        public void SaveToDatabase(Invoice invoice)
        {
            Console.WriteLine($"Счет-фактура {invoice.Id} сохранена в БД.");
        }
    }

    // ======== OCP ========
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double amount);
    }
    public class RegularDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount;
    }
    public class SilverDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount * 0.9;
    }
    public class GoldDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount * 0.8;
    }
    public class PlatinumDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount) => amount * 0.7;
    }
    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _discountStrategy;

        public DiscountCalculator(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public double Calculate(double amount)
        {
            return _discountStrategy.ApplyDiscount(amount);
        }
    }

    // ======== ISP ========
    public interface IWorkable
    {
        void Work();
    }
    public interface IEatable
    {
        void Eat();
    }
    public interface ISleepable
    {
        void Sleep();
    }
    public class HumanWorker : IWorkable, IEatable, ISleepable
    {
        public void Work() => Console.WriteLine("Человек работает");
        public void Eat() => Console.WriteLine("Человек ест");
        public void Sleep() => Console.WriteLine("Человек спит");
    }
    public class RobotWorker : IWorkable
    {
        public void Work() => Console.WriteLine("Робот работает");
    }

    // ======== DIP ========
    public interface IMessageService
    {
        void SendMessage(string message);
    }
    public class EmailService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка Email: {message}");
        }
    }
    public class SmsService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Отправка SMS: {message}");
        }
    }
    public class Notification
    {
        private readonly IMessageService _messageService;

        public Notification(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Send(string message)
        {
            _messageService.SendMessage(message);
        }
    }

    // ======== Main ========
    class Program
    {
        static void Main(string[] args)
        {
            var invoice = new Invoice
            {
                Id = 1,
                TaxRate = 0.2,
                Items = new List<Item>
                {
                    new Item { Name = "Товар 1", Price = 100 },
                    new Item { Name = "Товар 2", Price = 200 }
                }
            };
            var calculator = new InvoiceCalculator();
            double total = calculator.CalculateTotal(invoice);
            Console.WriteLine($"Итоговая сумма счета: {total}");
            new InvoiceRepository().SaveToDatabase(invoice);

            var silverCalc = new DiscountCalculator(new SilverDiscount());
            Console.WriteLine($"Цена со скидкой (Silver): {silverCalc.Calculate(1000)}");
            var platinumCalc = new DiscountCalculator(new PlatinumDiscount());
            Console.WriteLine($"Цена со скидкой (Platinum): {platinumCalc.Calculate(1000)}");

            IWorkable human = new HumanWorker();
            human.Work();
            ((HumanWorker)human).Eat();
            ((HumanWorker)human).Sleep();
            IWorkable robot = new RobotWorker();
            robot.Work();

            var emailNotification = new Notification(new EmailService());
            emailNotification.Send("Добро пожаловать!");
            var smsNotification = new Notification(new SmsService());
            smsNotification.Send("Ваш код: 1234");
        }
    }
}