namespace ClassLibrary
{
    public abstract class SupportHandler
    {
        protected SupportHandler _nextHandler;

        public void SetNext(SupportHandler nextHandler)
        {
            _nextHandler = nextHandler;
        }

        public abstract bool HandleRequest();
    }

    public class BotSupport : SupportHandler
    {
        public override bool HandleRequest()
        {
            Console.WriteLine("Бот: Ваше питання стосується балансу рахунку? (так/ні)");
            string answer = Console.ReadLine()?.ToLower();
            if (answer == "так")
            {
                Console.WriteLine("Бот: Ваш баланс становить 100 грн. Дякуємо за звернення!");
                return true; 
            }
            return _nextHandler != null && _nextHandler.HandleRequest();
        }
    }

    public class OperatorSupport : SupportHandler
    {
        public override bool HandleRequest()
        {
            Console.WriteLine("Оператор: Ваше питання стосується налаштування інтернету? (так/ні)");
            string answer = Console.ReadLine()?.ToLower();
            if (answer == "так")
            {
                Console.WriteLine("Оператор: Відправляю вам автоматичні налаштування. Дякуємо!");
                return true;
            }
            return _nextHandler != null && _nextHandler.HandleRequest();
        }
    }

    public class TechSupport : SupportHandler
    {
        public override bool HandleRequest()
        {
            Console.WriteLine("Тех. спец: У вас немає сигналу мережі? (так/ні)");
            string answer = Console.ReadLine()?.ToLower();
            if (answer == "так")
            {
                Console.WriteLine("Тех. спец: Ми перезавантажили вашу лінію. Спробуйте ще раз.");
                return true;
            }
            return _nextHandler != null && _nextHandler.HandleRequest();
        }
    }

    public class ManagerSupport : SupportHandler
    {
        public override bool HandleRequest()
        {
            Console.WriteLine("Менеджер: Ви хочете подати скаргу або змінити тариф? (так/ні)");
            string answer = Console.ReadLine()?.ToLower();
            if (answer == "так")
            {
                Console.WriteLine("Менеджер: Ваша заявка прийнята в обробку. Дякуємо!");
                return true;
            }
            return false;
        }
    }
}