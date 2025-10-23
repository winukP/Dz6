using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
namespace D
{
    class EmploymentAgency
    {
        protected string name;
        protected string surname;
        protected string patronymic;
        protected long numberphone;
        protected string email;
        protected string city;
        protected string direction;
        protected string[] experience;
        public string Name { get { return name; } set { name = value; } }
        public string Surname { get { return surname; } set { surname = value; } }
        public string Patronymic { get { return patronymic; } set { patronymic = value; } }
        public long Numberphone { get { return numberphone; } set { numberphone = value; } }
        public string Email { get { return email; } set { email = value; } }    
        public string City { get { return city; } set { city = value; } }  
        public string Direction { get { return direction; } set { direction = value; }  }
        public string[] Experience { get { return experience; } set { experience = value; } }   
        public EmploymentAgency(string name, string surname, string patronymic, long numberphone, string email, string city, string direction, string[] experience)
        {
            Name = name;
            Surname = surname;
            Patronymic = patronymic;
            Numberphone = numberphone;
            Email = email;
            City = city;
            Direction = direction;
            Experience = experience;
        }
        public bool ValidPhoneNumber()
        {
            string phoneStr = numberphone.ToString();
            return phoneStr.Length >= 10 && phoneStr.Length <= 12;
        }
        public bool ValidEmail()
        {
            return !string.IsNullOrEmpty(email) && email.Contains("@") && email.Contains(".");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"ФИО: {surname} {name} {patronymic}");
            Console.WriteLine($"Телефон: {numberphone}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Город: {city}");
            Console.WriteLine($"Направление: {direction}");

            Console.WriteLine("Опыт работы:");
            if (experience.Length > 0)
            {
                for (int i = 0; i < experience.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {experience[i]}");
                }
            }
            else
            {
                Console.WriteLine("Опыт работы отсутствует");
            }
        }
        public string Uroven(string[] experience)
        {
            int count = experience.Length;
            if (count > 0)
            {
                return "Опыт есть";
            }
            else
            {
                return "Щпыта нет";
            }
        }

    }
    class Programming: EmploymentAgency
    {
        private string programmingLanguage;
        private string specialization;
        public string ProgrammingLanguage { get { return programmingLanguage; } set { programmingLanguage = value; } }
        public string Specialization { get { return specialization; } set { specialization = value; } }
        public Programming(string name, string surname, string patronymic, long numberphone,
                      string email, string city, string direction, string[] experience,
                      string programmingLanguage, string specialization)
        : base(name, surname, patronymic, numberphone, email, city, direction, experience)
        {
            ProgrammingLanguage = programmingLanguage;
            Specialization = specialization;
        }

        public void Skills()
        {
            Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
            Console.WriteLine($"Специализация: {Specialization}");
        }
        public void Check()
        {
            for (int i = 0; i < experience.Length; i++)
            {
                if (experience[i] == "Google")
                {
                    Console.WriteLine("Рекомендован");
                    break;
                }
            }
        }
    }
    class Marketing : EmploymentAgency
    {
        private string marketingType;
        private string tools;

        public string MarketingType { get { return marketingType; } set { marketingType = value; } }
        public string Tools { get { return tools; } set { tools = value; } }

        public Marketing(string name, string surname, string patronymic, long numberphone,
                      string email, string city, string direction, string[] experience,
                      string marketingType, string tools)
            : base(name, surname, patronymic, numberphone, email, city, direction, experience)
        {
            MarketingType = marketingType;
            Tools = tools;
        }

        public void Skills()
        {
            Console.WriteLine($"Тип маркетинга: {MarketingType}");
            Console.WriteLine($"Инструменты: {Tools}");
        }

        public void Check()
        {
            for (int i = 0; i < experience.Length; i++)
            {
                if (experience[i] == "Яндекс")
                {
                    Console.WriteLine("Рекомендован для digital-маркетинга");
                    break;
                }
            }
        }
    }
    class Lawyer : EmploymentAgency
    {
        private string lawSpecialization;
        private string casesType;

        public string LawSpecialization { get { return lawSpecialization; } set { lawSpecialization = value; } }
        public string CasesType { get { return casesType; } set { casesType = value; } }

        public Lawyer(string name, string surname, string patronymic, long numberphone,
                      string email, string city, string direction, string[] experience,
                      string lawSpecialization, string casesType)
            : base(name, surname, patronymic, numberphone, email, city, direction, experience)
        {
            LawSpecialization = lawSpecialization;
            CasesType = casesType;
        }

        public void Skills()
        {
            Console.WriteLine($"Юридическая специализация: {LawSpecialization}");
            Console.WriteLine($"Тип дел: {CasesType}");
        }

        public void Check()
        {
            for (int i = 0; i < experience.Length; i++)
            {
                if (experience[i] == "Адвокатская палата")
                {
                    Console.WriteLine("Рекомендован для сложных судебных дел");
                    break;
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //первый
            EmploymentAgency person1 = new EmploymentAgency(
                "Кирилл", "Архипов", "Георгиевич", 89370164830, 
                "winukplay@gmail.com", "Казань", "Программирование", 
                new string[] { "Google", "Yndex", "Amazon" }
                );
            person1.PrintInfo();
            Console.WriteLine(person1.Uroven(new string[] { "Google", "Yndex", "Amazon" }));
            Console.WriteLine($"Телефон : {person1.ValidPhoneNumber()}");
            Console.WriteLine($"Email : {person1.ValidEmail()}");
            Programming programmer = new Programming(
                "Кирилл", "Архипов", "Георгиевич", 89370164830,
                "winukplay@gmail.com", "Казань", "Программирование",
                new string[] { "Google", "Yndex", "Amazon" }, "C#", "Backend"
                );
            programmer.Skills();
            programmer.Check();
            EmploymentAgency person2 = new EmploymentAgency(
                "Мария", "Петрова", "Сергеевна", 89997654321,
                "maria@mail.ru", "СПб", "Маркетинг", 
                new string[] { "Яндекс", "Озон", "СберМаркет" }
                );
            Console.WriteLine();
            person2.PrintInfo();
            Console.WriteLine(person2.Uroven(new string[] { "Яндекс", "Озон", "СберМаркет" }));
            Console.WriteLine($"Телефон : {person2.ValidPhoneNumber()}");
            Console.WriteLine($"Email : {person2.ValidEmail()}");
            Marketing marketer = new Marketing(
                "Мария", "Иванова", "Петровна", 89991234567,
                "maria@mail.ru", "Москва", "Маркетинг",
                new string[] { "Яндекс", "Озон", "СберМаркет" },
                "Digital Marketing", "Google Analytics, Figma, Photoshop"
                );
            marketer.Skills();
            marketer.Check();
            Console.WriteLine();
            EmploymentAgency person3 = new EmploymentAgency(
                "Александр", "Петров", "Сергеевич", 79998887766,
                "petrov@law.ru", "Москва", "Юриспруденция",
                new string[] { "Адвокатская палата", "Юридическая фирма 'Право'", "Суд города Москвы" }
                );
            person3.PrintInfo();
            Console.WriteLine(person3.Uroven(new string[] { "Адвокатская палата", "Юридическая фирма 'Право'", "Суд города Москвы" }));
            Console.WriteLine($"Телефон : {person3.ValidPhoneNumber()}");
            Console.WriteLine($"Email : {person3.ValidEmail()}");
            Lawyer lawyer = new Lawyer(
                "Александр", "Петров", "Сергеевич", 79998887766,
                "petrov@law.ru", "Москва", "Юриспруденция",
                new string[] { "Адвокатская палата", "Юридическая фирма 'Право'", "Суд города Москвы" },
                "Уголовное право", "Судебные дела"
                );
            lawyer.Skills();
            lawyer.Check();

        }
    }
}
