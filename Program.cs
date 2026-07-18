using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text.RegularExpressions;

namespace JobAnnouncementProject
{
    public class InvalidInputException : Exception
    {
        public InvalidInputException(string message) : base(message) { }
    }

    public abstract class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
        public string UserType { get; set; }
    }

    public class Worker : User
    {
        public List<CV> CVs { get; set; } = new List<CV>();
        public List<string> Notifications { get; set; } = new List<string>();
    }

    public class Employer : User
    {
        public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
        public List<string> Notifications { get; set; } = new List<string>();
    }

    public class CV
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Specialization { get; set; }
        public string School { get; set; }
        public int UniversityScore { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public List<CompanyExperience> Companies { get; set; } = new List<CompanyExperience>();
        public List<LanguageSkill> Languages { get; set; } = new List<LanguageSkill>();
        public bool HasHonorsDiploma { get; set; }
        public string GitLink { get; set; }
        public string LinkedInLink { get; set; }
    }

    public class CompanyExperience
    {
        public string CompanyName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class LanguageSkill
    {
        public string Language { get; set; }
        public string Level { get; set; }
    }

    public class Vacancy
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public string RequiredSpecialization { get; set; }
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public double Salary { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public static class Logger
    {
        private static string logPath = "log.json";

        public static void Log(string message)
        {
            try
            {
                var logEntry = new { Time = DateTime.Now, Message = message };
                string json = JsonSerializer.Serialize(logEntry) + Environment.NewLine;
                File.AppendAllText(logPath, json);
            }
            catch
            {
            }
        }
    }

    public class Database
    {
        public List<Worker> Workers { get; set; } = new List<Worker>();
        public List<Employer> Employers { get; set; } = new List<Employer>();
    }

    public class DatabaseService
    {
        private string dbPath = "database.json";

        public Database LoadData()
        {
            try
            {
                if (!File.Exists(dbPath))
                {
                    Database initialDb = new Database();

                    Worker sampleWorker = new Worker
                    {
                        Username = "worker1",
                        Password = "123",
                        Name = "Ali",
                        Surname = "Aliyev",
                        City = "Baku",
                        Phone = "0501112233",
                        Age = 25,
                        UserType = "Worker"
                    };

                    Employer sampleEmployer = new Employer
                    {
                        Username = "employer1",
                        Password = "123",
                        Name = "Vali",
                        Surname = "Valiyev",
                        City = "Baku",
                        Phone = "0504445566",
                        Age = 40,
                        UserType = "Employer"
                    };

                    Vacancy sampleVacancy1 = new Vacancy
                    {
                        Title = "Backend Developer",
                        Description = "C# ve .NET Core bilen tecrubeli backend proqramci axtarilir.",
                        RequiredSpecialization = "Proqramlasdirma",
                        Salary = 1500,
                        IsActive = true
                    };

                    Vacancy sampleVacancy2 = new Vacancy
                    {
                        Title = "Frontend Developer",
                        Description = "Angular ve ya React bilen frontend proqramci axtarilir.",
                        RequiredSpecialization = "Dizayn",
                        Salary = 1200,
                        IsActive = true
                    };

                    sampleEmployer.Vacancies.Add(sampleVacancy1);
                    sampleEmployer.Vacancies.Add(sampleVacancy2);

                    initialDb.Workers.Add(sampleWorker);
                    initialDb.Employers.Add(sampleEmployer);
                    SaveData(initialDb);
                    return initialDb;
                }
                string json = File.ReadAllText(dbPath);
                return JsonSerializer.Deserialize<Database>(json) ?? new Database();
            }
            catch (Exception ex)
            {
                Logger.Log("Data oxunarken xeta bas verdi: " + ex.Message);
                return new Database();
            }
        }

        public void SaveData(Database db)
        {
            try
            {
                string json = JsonSerializer.Serialize(db, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dbPath, json);
            }
            catch (Exception ex)
            {
                Logger.Log("Data yazilarken xeta bas verdi: " + ex.Message);
            }
        }
    }

    public static class InputValidator
    {
        public static string ReadName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) || !Regex.IsMatch(input, "^[a-zA-Z]+$"))
                {
                    InvalidInputException ex = new InvalidInputException("Ad ve ya soyadda reqem/simvol ola bilmez ve bos buraxila bilmez!");
                    Logger.Log($"Xeta: {ex.Message}");
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return input;
            }
        }

        public static int ReadAge(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out int age) || age < 18 || age > 65)
                {
                    InvalidInputException ex = new InvalidInputException("Yas yalniz reqem olmali, 18-den kicik ve 65-den boyuk olmamalidir!");
                    Logger.Log($"Xeta: {ex.Message}");
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return age;
            }
        }

        public static int ReadUniversityScore(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out int score) || score < 0 || score > 700)
                {
                    InvalidInputException ex = new InvalidInputException("Universitet bali 0 ile 700 arasinda olmalidir!");
                    Logger.Log($"Xeta: {ex.Message}");
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return score;
            }
        }

        public static double ReadSalary(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!double.TryParse(input, out double salary) || salary <= 0)
                {
                    InvalidInputException ex = new InvalidInputException("Maas musbet reqem olmalidir!");
                    Logger.Log($"Xeta: {ex.Message}");
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return salary;
            }
        }

        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    InvalidInputException ex = new InvalidInputException("Bu sahe bos buraxila bilmez!");
                    Logger.Log($"Xeta: {ex.Message}");
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return input;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DatabaseService dbService = new DatabaseService();
            Database db = dbService.LoadData();

            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("--- IS ELANI SISTEMI ---");
                    Console.WriteLine("1. Sisteme giris");
                    Console.WriteLine("2. Qeydiyyat (Worker)");
                    Console.WriteLine("3. Qeydiyyat (Employer)");
                    Console.Write("Secim edin: ");
                    string mainChoice = Console.ReadLine();

                    if (mainChoice == "1")
                    {
                        Console.Write("Username: ");
                        string username = Console.ReadLine();
                        Console.Write("Password: ");
                        string password = Console.ReadLine();

                        Worker worker = db.Workers.FirstOrDefault(w => w.Username == username && w.Password == password);
                        if (worker != null)
                        {
                            Logger.Log($"Worker giris etdi: {username}");
                            ShowWorkerMenu(worker, db, dbService);
                            continue;
                        }

                        Employer employer = db.Employers.FirstOrDefault(e => e.Username == username && e.Password == password);
                        if (employer != null)
                        {
                            Logger.Log($"Employer giris etdi: {username}");
                            ShowEmployerMenu(employer, db, dbService);
                            continue;
                        }

                        Console.WriteLine("Istifadeci tapilmadi ve ya sifre sehvdir!");
                        Logger.Log($"Ugursuz giris cehdi: {username}");
                        Console.ReadKey();
                    }
                    else if (mainChoice == "2")
                    {
                        Worker w = new Worker();
                        w.Username = InputValidator.ReadString("Username: ");
                        w.Password = InputValidator.ReadString("Password: ");
                        w.Name = InputValidator.ReadName("Ad: ");
                        w.Surname = InputValidator.ReadName("Soyad: ");
                        w.City = InputValidator.ReadString("Seher: ");
                        w.Phone = InputValidator.ReadString("Telefon: ");
                        w.Age = InputValidator.ReadAge("Yas: ");
                        w.UserType = "Worker";

                        db.Workers.Add(w);
                        dbService.SaveData(db);
                        Logger.Log($"Yeni worker qeydiyyatdan kecdi: {w.Username}");
                        Console.WriteLine("Worker ugurla qeyde alindi!");
                        Console.ReadKey();
                    }
                    else if (mainChoice == "3")
                    {
                        Employer e = new Employer();
                        e.Username = InputValidator.ReadString("Username: ");
                        e.Password = InputValidator.ReadString("Password: ");
                        e.Name = InputValidator.ReadName("Ad: ");
                        e.Surname = InputValidator.ReadName("Soyad: ");
                        e.City = InputValidator.ReadString("Seher: ");
                        e.Phone = InputValidator.ReadString("Telefon: ");
                        e.Age = InputValidator.ReadAge("Yas: ");
                        e.UserType = "Employer";

                        db.Employers.Add(e);
                        dbService.SaveData(db);
                        Logger.Log($"Yeni employer qeydiyyatdan kecdi: {e.Username}");
                        Console.WriteLine("Employer ugurla qeyde alindi!");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log($"Gozlenilmez xeta: {ex.Message}");
                    Console.WriteLine("Sistemde gozlenilmez xeta bas verdi, sistem yeniden basladilir.");
                    Console.ReadKey();
                }
            }
        }

        static void ShowWorkerMenu(Worker worker, Database db, DatabaseService dbService)
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine($"Xos geldiniz, {worker.Name} {worker.Surname} (Worker)");
                    Console.WriteLine("1. CV elave et");
                    Console.WriteLine("2. Vakansiyalari filter et ve axtar");
                    Console.WriteLine("3. Bildirisleri gor");
                    Console.WriteLine("4. Cixis");
                    Console.Write("Secim edin: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        CV newCV = new CV();
                        newCV.Specialization = InputValidator.ReadString("Ixtisas: ");
                        newCV.School = InputValidator.ReadString("Mekteb: ");
                        newCV.UniversityScore = InputValidator.ReadUniversityScore("Uni qebul bali: ");
                        newCV.GitLink = InputValidator.ReadString("Git link: ");
                        newCV.LinkedInLink = InputValidator.ReadString("Linkedin link: ");

                        worker.CVs.Add(newCV);
                        dbService.SaveData(db);
                        Logger.Log($"{worker.Username} yeni CV elave etdi.");
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Axtarmaq istediyiniz ixtisasi yazin: ");
                        string spec = Console.ReadLine();
                        var filteredVacancies = db.Employers
                            .SelectMany(e => e.Vacancies)
                            .Where(v => v.RequiredSpecialization.Contains(spec, StringComparison.OrdinalIgnoreCase) && v.IsActive)
                            .ToList();

                        foreach (var v in filteredVacancies)
                        {
                            Console.WriteLine($"Vakansiya: {v.Title} | Maas: {v.Salary} | Ixtisas: {v.RequiredSpecialization}");
                        }
                        Console.ReadKey();
                    }
                    else if (choice == "3")
                    {
                        foreach (var notif in worker.Notifications)
                        {
                            Console.WriteLine(notif);
                        }
                        Console.ReadKey();
                    }
                    else if (choice == "4")
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log($"Worker menusunda xeta: {ex.Message}");
                    Console.WriteLine("Emeliyyat zamani xeta bas verdi!");
                    Console.ReadKey();
                }
            }
        }

        static void ShowEmployerMenu(Employer employer, Database db, DatabaseService dbService)
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine($"Xos geldiniz, {employer.Name} {employer.Surname} (Employer)");
                    Console.WriteLine("1. Vakansiya elave et");
                    Console.WriteLine("2. Iscileri (CV-leri) filter et ve axtar");
                    Console.WriteLine("3. Bildirisleri gor");
                    Console.WriteLine("4. Cixis");
                    Console.Write("Secim edin: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Vacancy v = new Vacancy();
                        v.Title = InputValidator.ReadString("Vakansiya adi: ");
                        v.Description = InputValidator.ReadString("Tesvir: ");
                        v.RequiredSpecialization = InputValidator.ReadString("Teleb olunan ixtisas: ");
                        v.Salary = InputValidator.ReadSalary("Maas: ");

                        employer.Vacancies.Add(v);
                        dbService.SaveData(db);
                        Logger.Log($"{employer.Username} yeni vakansiya elave etdi: {v.Title}");
                    }
                    else if (choice == "2")
                    {
                        int minScore = InputValidator.ReadUniversityScore("Minimum uni bali daxil edin: ");
                        var filteredCVs = db.Workers
                            .SelectMany(w => w.CVs)
                            .Where(c => c.UniversityScore >= minScore)
                            .ToList();

                        foreach (var cv in filteredCVs)
                        {
                            Console.WriteLine($"Ixtisas: {cv.Specialization} | Bal: {cv.UniversityScore} | Git: {cv.GitLink}");
                        }
                        Console.ReadKey();
                    }
                    else if (choice == "3")
                    {
                        foreach (var notif in employer.Notifications)
                        {
                            Console.WriteLine(notif);
                        }
                        Console.ReadKey();
                    }
                    else if (choice == "4")
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log($"Employer menusunda xeta: {ex.Message}");
                    Console.WriteLine("Emeliyyat zamani xeta bas verdi!");
                    Console.ReadKey();
                }
            }
        }
    }
}