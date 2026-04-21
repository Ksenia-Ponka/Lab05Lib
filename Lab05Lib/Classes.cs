namespace Lab05Lib
{
    public class Classes
    {

        class Passport
        {
            public string LastName;
            public string FirstName;
            public string MiddleName;
            public string PassportNumber;
            public string Nationality;
            public DateTime BirthDate;
            public DateTime IssueDate;
            public DateTime ExpiryDate;
            public bool IsBiometric;

            public bool IsValid()
            {
                return DateTime.Now <= ExpiryDate;
            }

            static void Main()
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.InputEncoding = System.Text.Encoding.UTF8;

                Passport p = new Passport();

                Console.Write("Введіть прізвище: ");
                p.LastName = Console.ReadLine();

                Console.Write("Введіть ім’я: ");
                p.FirstName = Console.ReadLine();

                Console.Write("Введіть по батькові: ");
                p.MiddleName = Console.ReadLine();

                Console.Write("Введіть номер паспорта: ");
                p.PassportNumber = Console.ReadLine();

                Console.Write("Введіть громадянство: ");
                p.Nationality = Console.ReadLine();

                Console.Write("Введіть дату народження (yyyy-mm-dd): ");
                p.BirthDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Введіть дату видачі (yyyy-mm-dd): ");
                p.IssueDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Введіть дату закінчення (yyyy-mm-dd): ");
                p.ExpiryDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Чи біометричний паспорт? (y/n): ");
                ConsoleKeyInfo key = Console.ReadKey();
                Console.WriteLine();
                p.IsBiometric = key.Key == ConsoleKey.Y;

                bool isValid = p.IsValid();

                Console.WriteLine();
                Console.WriteLine(new string('-', 45));
                Console.WriteLine("Дані про паспорт:");
                Console.WriteLine(new string('-', 45));

                Console.WriteLine("ПІБ: " + p.LastName + " " + p.FirstName + " " + p.MiddleName);
                Console.WriteLine("Номер: " + p.PassportNumber);
                Console.WriteLine("Громадянство: " + p.Nationality);
                Console.WriteLine("Дата народження: " + p.BirthDate.ToShortDateString());
                Console.WriteLine("Дата видачі: " + p.IssueDate.ToShortDateString());
                Console.WriteLine("Дійсний до: " + p.ExpiryDate.ToShortDateString());
                Console.WriteLine("Біометричний: " + (p.IsBiometric ? "Так" : "Ні"));

                Console.WriteLine();
                Console.WriteLine("Статус паспорта: " + (isValid ? "Дійсний" : "Недійсний"));
            }
        }
    }
}



