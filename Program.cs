namespace ConsoleAppLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PersonData hubert = CreatePersonData();
            PrintPersonData(hubert);
        }

        static PersonData CreatePersonData()
        {
            PersonData personData = new PersonData();
            personData.FirstName = ReadRequiredString("Podaj imię: ");
            personData.LastName = ReadRequiredString("Podaj nazwisko: ");
            personData.birthDateTime = ReadDateTime();
            personData.HeigthCm = ReadHeightCm();
            personData.Age = CalculateAge(personData.birthDateTime);
            return personData;
        }
        
        static void PrintPersonData(PersonData person)
        {
            Console.WriteLine();
            Console.WriteLine("=== Dane Osoby ===");
            Console.WriteLine($"Imie i nazwisko: {person.FirstName} {person.LastName}");
            Console.WriteLine($"Data urodzin: {person.birthDateTime}");
            Console.WriteLine($"Wiek: {person.Age}");
            Console.WriteLine($"Wzrost w cm: {person.HeigthCm}");
        }

        static string ReadRequiredString(string label)
        {
            Console.Write(label);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Błedne dane. Wartość domyślna");
                return "Unknown";
            }

            return input.Trim();
        }

        static DateTime ReadDateTime()
        {
            Console.Write("Podaj datę urodzenia (yyyy-MM-dd): ");
            DateTime birthDate;

            try
            {
                birthDate = DateTime.Parse(Console.ReadLine());
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Błędne dane, ustawiono wartość domyślną");
                return DateTime.MinValue;
            }

            if (birthDate > DateTime.Now)
            {
                Console.WriteLine("Data z przyszłości, ustawiono wartość domyślną");
            }

            return birthDate;
        }

        static int ReadInt(string label)
        {
            Console.Write(label);

            try
            {
                return int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Błędne dane, zwracam wartość domyślną");
                return -1;
            }
        }

        static int ReadHeightCm()
        {
            int height = ReadInt("Podaj wzrost w cm: ");

            if (height < 50 || height > 300)
            {
                Console.WriteLine("Wzrost poza zakresem. Ustawiono 0");
                return 0;
            }

            return height;
        }

        static int CalculateAge(DateTime birthDate)
        {
            if (birthDate == DateTime.MinValue)
            {
                Console.WriteLine("Brak daty urodzin, nie można obliczyć wieku.");
                return -1;
            }

            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }

    struct PersonData
    {
        public string FirstName;
        public string LastName;
        public DateTime birthDateTime;
        public int HeigthCm;
        public int Age;        
    }
}
