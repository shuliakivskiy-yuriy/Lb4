using System;

namespace ChainOfResponsibilityLab
{
    public interface ISupportHandler
    {
        ISupportHandler SetNext(ISupportHandler handler);
        bool HandleRequest(int request);
    }

    public abstract class AbstractSupportHandler : ISupportHandler
    {
        private ISupportHandler _nextHandler;

        public ISupportHandler SetNext(ISupportHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual bool HandleRequest(int request)
        {
            if (_nextHandler != null)
            {
                return _nextHandler.HandleRequest(request);
            }
            return false;
        }
    }

    public class BotHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(int request)
        {
            if (request == 1)
            {
                Console.WriteLine("\n[Рівень 1] БОТ: Ваш тарифний план 'Базовий', залишок на рахунку 150 грн. Питання вирішено.");
                return true;
            }
            return base.HandleRequest(request);
        }
    }

    public class BillingDepartmentHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(int request)
        {
            if (request == 2)
            {
                Console.WriteLine("\n[Рівень 2] ФІНАНСОВИЙ ВІДДІЛ: Ми перевірили ваші останні платежі. Помилку списання виправлено.");
                return true;
            }
            return base.HandleRequest(request);
        }
    }

    public class TechSupportHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(int request)
        {
            if (request == 3)
            {
                Console.WriteLine("\n[Рівень 3] ТЕХНІЧНА ПІДТРИМКА: Ми перезавантажили ваше підключення на комутаторі. Перевірте зв'язок.");
                return true;
            }
            return base.HandleRequest(request);
        }
    }

    public class OperatorHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(int request)
        {
            if (request == 4)
            {
                Console.WriteLine("\n[Рівень 4] ОПЕРАТОР: Добрий день! Мене звати Олена, чим можу вам допомогти?");
                return true;
            }
            return base.HandleRequest(request);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var bot = new BotHandler();
            var billing = new BillingDepartmentHandler();
            var tech = new TechSupportHandler();
            var humanOperator = new OperatorHandler();

            bot.SetNext(billing).SetNext(tech).SetNext(humanOperator);

            bool isResolved = false;

            while (!isResolved)
            {
                Console.WriteLine("\nСЛУЖБА ПІДТРИМКИ КОРИСТУВАЧІВ:");
                Console.WriteLine("Натисніть відповідну цифру для отримання допомоги:");
                Console.WriteLine("1 - Дізнатися баланс та тариф (Автовідповідач)");
                Console.WriteLine("2 - Питання щодо оплати та рахунків (Фінансовий відділ)");
                Console.WriteLine("3 - Не працює послуга / технічні проблеми (Техпідтримка)");
                Console.WriteLine("4 - З'єднати з живим оператором");
                Console.WriteLine("5 - Інше питання (згенерує помилку для перевірки повторення меню)");
                Console.Write("Ваш вибір: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice))
                {
                    isResolved = bot.HandleRequest(choice);

                    if (!isResolved)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[Помилка] Жоден рівень підтримки не зміг обробити ваш запит (Handler не знайдено). Спробуйте ще раз.");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n[Помилка] Будь ласка, введіть число.");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nДякуємо за звернення до нашої служби підтримки. Гарного дня!");
            Console.ResetColor();

            Console.ReadLine();
        }
    }
}