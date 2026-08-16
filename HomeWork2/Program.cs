using HomeWork2.Task1;
using HomeWork2.Task2;
using HomeWork2.Task3;
using HomeWork2.Task4;
class Program
{
    public static void Main()
    {
        int Choice = 0;
        do
        {
            ShowMenu();
            string input = Console.ReadLine();
            if (int.TryParse(input, out Choice))
            {
                switch (Choice)
                {
                    case 1:
                        RunExercice1();
                        break;
                    case 2:
                        RunExercice2();
                        break;
                    case 3:
                        RunExercice3();
                        break;
                    case 4:
                        RunExercice4();
                        break;
                }
            }
        } while (Choice != 5);
    }

    public static void ShowMenu()
    {
        Console.Clear();// پاک کردن صفحه
        Console.WriteLine("------------- HomeWork2 Menu -------------");
        Console.WriteLine("1- RunExercice1(Student Class)");
        Console.WriteLine("2- RunExercice2(BankAccont Class)");
        Console.WriteLine("3- RunExercice3(Statistics Class : Analyz 3 double Numbers)");
        Console.WriteLine("4- RunExercice4(int Number Analyzer)");
        Console.WriteLine("5- Exit");
        Console.Write("Choose an Option: ");
    }

    public static void RunExercice1()
    {

            Console.Clear();
            Console.Write("inter your name: ");
            string name = Console.ReadLine();
            Console.Write("inter your age: ");
            string age = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(age))
            {
                Console.WriteLine("name/age cannot be empty please Correct your mistake in next try");

            }
            else if (!int.TryParse(age, out int _age) || _age < 1)
            {

                {
                    Console.WriteLine("age must be a integer number bigger than zero so correct your mistake next time");

                }
            }
            else
            {
                Student student = new Student(name, _age);
                student.Introduce();

            }

        Console.ReadKey();
    }
    public static void Exercice2ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("------------- Simple ATM Menu -------------");
        Console.WriteLine("1- Show Balance");
        Console.WriteLine("2- Withdraw Cash");
        Console.WriteLine("3- Deposit Cash");
        Console.WriteLine("4- Exit");
        Console.Write("Choose an Option: ");
    }
    public static void RunExercice2()
    {
        int Choice = 0;
        BankAccont bankAccont = new BankAccont();
        do
        {
            Exercice2ShowMenu();
            string inpute = Console.ReadLine();
            Choice = int.Parse(inpute);
            switch (Choice)
            {
                case 1:
                    bankAccont.ShowBalance();
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Write("Please Enter the Amount you want to Withdraw : ");
                    double Amount1 = int.Parse(Console.ReadLine());
                    bankAccont.Withdraw(Amount1);
                    Console.ReadKey();

                    break;
                case 3:
                    Console.Write("Please Enter the Amount you want to Deposit : ");
                    double Amount2 = int.Parse(Console.ReadLine());
                    bankAccont.Deposit(Amount2);
                    Console.ReadKey();
                    break;

            }
        } while (Choice != 4);

        Console.ReadKey();

    }
    public static void RunExercice3()
    {
        Console.Clear();
        Console.Write("Please Enter number 1: ");
        double input1 = double.Parse(Console.ReadLine());
        Console.Write("Please Enter number 2: ");
        double input2 = double.Parse(Console.ReadLine());
        Console.Write("Please Enter number 3: ");
        double input3 = double.Parse(Console.ReadLine());
        Statistics statistics = new Statistics();
        Console.WriteLine($"The numbers you Enterd: {input1},{input2},{input3}");
        statistics.AnalayzeNumbers(input1, ref input2, out input3);
        Console.WriteLine($"Your numbers after analyz: {input1},{input2},{input3}");
        Console.ReadKey();
    }
    public static void RunExercice4()
    {
        int max = 0;
        double average;
        Console.Write("How many numbers you want to analyze? : ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int count) && count >= 0)
        {

            int[] num = new int[count];
            for (int i = 0; i < count; i++)
            {
                Console.Write($"Please enter number {i + 1}: ");
                num[i] = int.Parse(Console.ReadLine());
            }

            ArrayAnalyzer analyzer = new ArrayAnalyzer();
            analyzer.AnalyzArray(num, ref max, out average);
            Console.WriteLine($"Maximum: {max}\nAvrage: {average}");
        }
        else
        {
            Console.WriteLine("wrong input!!");
        }
        Console.ReadKey();

    }
}
