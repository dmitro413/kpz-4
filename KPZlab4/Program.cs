using ClassLibrary;
namespace KPZlabB4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ЗАВДАННЯ 1: Ланцюжок відповідальностей ===");
            RunTask1();

            Console.WriteLine("\n=== ЗАВДАННЯ 2: Посередник ===");
            RunTask2();

            Console.WriteLine("\n=== ЗАВДАННЯ 5: Мементо ===");
            RunTask5();
        }
        static void RunTask1()
        {
            var bot = new BotSupport();
            var operatorSupport = new OperatorSupport();
            var techSupport = new TechSupport();
            var manager = new ManagerSupport();

            bot.SetNext(operatorSupport);
            operatorSupport.SetNext(techSupport);
            techSupport.SetNext(manager);

            bool isResolved = false;

            while (!isResolved)
            {
                Console.WriteLine("\n--- Запуск меню підтримки ---");
                isResolved = bot.HandleRequest();
                if (!isResolved)
                {
                    Console.WriteLine("Система: Жоден рівень не зміг обробити ваш запит. Починаємо спочатку...");
                }
            }
        }

        static void RunTask2()
        {
            var runways = new Runway[] { new Runway(), new Runway() };
            var aircrafts = new Aircraft[]
            {
            new Aircraft("Boeing-737", 100),
            new Aircraft("Airbus-A320", 120),
            new Aircraft("F-16", 50)
            };

            var commandCentre = new CommandCentre(runways, aircrafts);

            aircrafts[0].Land();
            Console.WriteLine();

            aircrafts[1].Land();
            Console.WriteLine();

            aircrafts[2].Land();
            Console.WriteLine();

            aircrafts[0].TakeOff();
            Console.WriteLine();

            aircrafts[2].Land();
        }

        static void RunTask5()
        {
            var editor = new TextEditor();

            editor.Type("Перший рядок. ");
            editor.Document.Print();

            editor.Type("Другий рядок. ");
            editor.Document.Print();

            editor.Type("ПОМИЛКОВИЙ ТЕКСТ.");
            editor.Document.Print();

            editor.Undo();
            editor.Document.Print();

            editor.Undo();
            editor.Document.Print();
        }
    }
}
