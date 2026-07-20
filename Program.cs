using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace JobAnnouncementProject
{
    public class InvalidInputException : Exception
    {
        public InvalidInputException(string message) : base(message) { }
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
            catch { }
        }
    }

    public delegate void NotificationHandler(string userId, string message);

    public static class NotificationService
    {
        public static event NotificationHandler OnNotificationSent;

        public static void SendNotification(string userId, string message)
        {
            OnNotificationSent?.Invoke(userId, message);
        }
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
        public List<string> Notifications { get; set; } = new List<string>();
    }

    public class Worker : User
    {
        public List<CV> CVs { get; set; } = new List<CV>();
    }

    public class Employer : User
    {
        public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
    }

    public class CV
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Specialization { get; set; }
        public string School { get; set; }
        public int UniversityScore { get; set; }
        public string GitLink { get; set; }
        public string LinkedInLink { get; set; }
    }

    public class Vacancy
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid EmployerId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string RequiredSpecialization { get; set; }
        public double Salary { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class JobApplication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid VacancyId { get; set; }
        public Guid WorkerId { get; set; }
        public Guid CVId { get; set; }
        public string Status { get; set; } = "Gozlemede";
        public DateTime AppliedAt { get; set; } = DateTime.Now;
    }

    public class Database
    {
        public List<Worker> Workers { get; set; } = new List<Worker>();
        public List<Employer> Employers { get; set; } = new List<Employer>();
        public List<JobApplication> Applications { get; set; } = new List<JobApplication>();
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
                    SaveData(initialDb);
                    return initialDb;
                }
                string json = File.ReadAllText(dbPath);
                return JsonSerializer.Deserialize<Database>(json) ?? new Database();
            }
            catch (Exception ex)
            {
                Logger.Log("Data oxunarken xeta: " + ex.Message);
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
                Logger.Log("Data yazilarken xeta: " + ex.Message);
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
                    Console.WriteLine("Xeta: Ad/Soyad yalniz herflerden ibaret olmalidir!");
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
                if (!int.TryParse(Console.ReadLine(), out int age) || age < 18 || age > 65)
                {
                    Console.WriteLine("Xeta: Yas 18-65 araliginda olmalidir!");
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
                if (!int.TryParse(Console.ReadLine(), out int score) || score < 0 || score > 700)
                {
                    Console.WriteLine("Xeta: Bal 0-700 arasinda olmalidir!");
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
                if (!double.TryParse(Console.ReadLine(), out double salary) || salary <= 0)
                {
                    Console.WriteLine("Xeta: Maas musbet eded olmalidir!");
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
                    Console.WriteLine("Xeta: Bu sahe bos buraxila bilmez!");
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

            NotificationService.OnNotificationSent += (userId, message) =>
            {
                var worker = db.Workers.FirstOrDefault(w => w.Id.ToString() == userId);
                if (worker != null) worker.Notifications.Add($"[{DateTime.Now:g}] {message}");

                var employer = db.Employers.FirstOrDefault(e => e.Id.ToString() == userId);
                if (employer != null) employer.Notifications.Add($"[{DateTime.Now:g}] {message}");
            };

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== IS ELANI SISTEMI ===");
                Console.WriteLine("1. Giris");
                Console.WriteLine("2. Qeydiyyat (Worker)");
                Console.WriteLine("3. Qeydiyyat (Employer)");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim: ");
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
                        ShowWorkerMenu(worker, db, dbService);
                        continue;
                    }

                    Employer employer = db.Employers.FirstOrDefault(e => e.Username == username && e.Password == password);
                    if (employer != null)
                    {
                        ShowEmployerMenu(employer, db, dbService);
                        continue;
                    }

                    Console.WriteLine("Istifadeci tapilmadi!");
                    Console.ReadKey();
                }
                else if (mainChoice == "2")
                {
                    Worker w = new Worker();
                    w.Username = InputValidator.ReadString("Username: ");
                    w.Password = InputValidator.ReadString("Password: ");
                    w.Name = InputValidator.ReadName("Ad: ");
                    w.Surname = InputValidator.ReadName("Soyad: ");
                    w.Age = InputValidator.ReadAge("Yas: ");
                    w.UserType = "Worker";

                    db.Workers.Add(w);
                    dbService.SaveData(db);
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
                    e.Age = InputValidator.ReadAge("Yas: ");
                    e.UserType = "Employer";

                    db.Employers.Add(e);
                    dbService.SaveData(db);
                    Console.WriteLine("Employer ugurla qeyde alindi!");
                    Console.ReadKey();
                }
                else if (mainChoice == "0") break;
            }
        }

        static void ShowWorkerMenu(Worker worker, Database db, DatabaseService dbService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--- WORKER PANEL: {worker.Name} ---");
                Console.WriteLine("1. CV İdareetmesi (CRUD)");
                Console.WriteLine("2. Vakansiyalar və Muraciet Et");
                Console.WriteLine("3. Muracietlerimin Statusu");
                Console.WriteLine("4. Bildirisler");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim: ");
                string choice = Console.ReadLine();

                if (choice == "1") ManageWorkerCVs(worker, db, dbService);
                else if (choice == "2") BrowseAndApplyVacancies(worker, db, dbService);
                else if (choice == "3") ViewApplications(worker, db);
                else if (choice == "4") ShowNotifications(worker);
                else if (choice == "0") break;
            }
        }

        static void ManageWorkerCVs(Worker worker, Database db, DatabaseService dbService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== CV IDAREETMESİ (CRUD) ===");
                Console.WriteLine("1. CV-lerimi Goster");
                Console.WriteLine("2. Yeni CV Elave Et");
                Console.WriteLine("3. CV Yenile (Update)");
                Console.WriteLine("4. CV Sil (Delete)");
                Console.WriteLine("0. Geri");
                Console.Write("Secim: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    if (!worker.CVs.Any()) Console.WriteLine("Hec bir CV yoxdur.");
                    else
                    {
                        for (int i = 0; i < worker.CVs.Count; i++)
                        {
                            var cv = worker.CVs[i];
                            Console.WriteLine($"[{i + 1}] Ixtisas: {cv.Specialization} | Uni Bal: {cv.UniversityScore} | Mekteb: {cv.School}");
                        }
                    }
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    CV cv = new CV();
                    cv.Specialization = InputValidator.ReadString("Ixtisas: ");
                    cv.School = InputValidator.ReadString("Mekteb: ");
                    cv.UniversityScore = InputValidator.ReadUniversityScore("Uni Bali: ");
                    cv.GitLink = InputValidator.ReadString("Git Link: ");
                    cv.LinkedInLink = InputValidator.ReadString("LinkedIn: ");

                    worker.CVs.Add(cv);
                    dbService.SaveData(db);
                    Console.WriteLine("CV ugurla elave edildi!");
                    Console.ReadKey();
                }
                else if (choice == "3")
                {
                    if (!worker.CVs.Any()) { Console.WriteLine("Yenilenecek CV tapilmadi."); Console.ReadKey(); continue; }
                    for (int i = 0; i < worker.CVs.Count; i++)
                        Console.WriteLine($"[{i + 1}] {worker.CVs[i].Specialization}");

                    Console.Write("Yenilemek istediyiniz CV nomresini secin: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= worker.CVs.Count)
                    {
                        var cv = worker.CVs[idx - 1];
                        cv.Specialization = InputValidator.ReadString("Yeni Ixtisas: ");
                        cv.UniversityScore = InputValidator.ReadUniversityScore("Yeni Bal: ");
                        dbService.SaveData(db);
                        Console.WriteLine("CV yenilendi!");
                    }
                    Console.ReadKey();
                }
                else if (choice == "4")
                {
                    if (!worker.CVs.Any()) { Console.WriteLine("Silinecek CV yoxdur."); Console.ReadKey(); continue; }
                    for (int i = 0; i < worker.CVs.Count; i++)
                        Console.WriteLine($"[{i + 1}] {worker.CVs[i].Specialization}");

                    Console.Write("Silmek istediyiniz CV nomresi: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= worker.CVs.Count)
                    {
                        worker.CVs.RemoveAt(idx - 1);
                        dbService.SaveData(db);
                        Console.WriteLine("CV silindi!");
                    }
                    Console.ReadKey();
                }
                else if (choice == "0") break;
            }
        }

        static void BrowseAndApplyVacancies(Worker worker, Database db, DatabaseService dbService)
        {
            Console.Clear();
            var vacancies = db.Employers.SelectMany(e => e.Vacancies).Where(v => v.IsActive).ToList();
            if (!vacancies.Any()) { Console.WriteLine("Aktiv vakansiya yoxdur."); Console.ReadKey(); return; }

            for (int i = 0; i < vacancies.Count; i++)
            {
                var v = vacancies[i];
                Console.WriteLine($"[{i + 1}] Title: {v.Title} | Ixtisas: {v.RequiredSpecialization} | Maas: {v.Salary}");
            }

            Console.Write("Muraciet etmek istediyiniz vakansiya N: (Geri ucun 0): ");
            if (int.TryParse(Console.ReadLine(), out int vIdx) && vIdx > 0 && vIdx <= vacancies.Count)
            {
                if (!worker.CVs.Any())
                {
                    Console.WriteLine("Muraciet etmek ucun evvelce CV yaratmalisiniz!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Hansi CV ile muraciet edirsiniz?");
                for (int i = 0; i < worker.CVs.Count; i++)
                    Console.WriteLine($"[{i + 1}] {worker.CVs[i].Specialization}");

                if (int.TryParse(Console.ReadLine(), out int cvIdx) && cvIdx > 0 && cvIdx <= worker.CVs.Count)
                {
                    var selectedVacancy = vacancies[vIdx - 1];
                    var selectedCV = worker.CVs[cvIdx - 1];

                    JobApplication app = new JobApplication
                    {
                        VacancyId = selectedVacancy.Id,
                        WorkerId = worker.Id,
                        CVId = selectedCV.Id
                    };

                    db.Applications.Add(app);

                    NotificationService.SendNotification(selectedVacancy.EmployerId.ToString(), 
                        $"{worker.Name} {worker.Surname} sizin '{selectedVacancy.Title}' vakansiyaniza muraciet etdi.");

                    dbService.SaveData(db);
                    Console.WriteLine("Muracietiniz ugurla gonderildi!");
                    Console.ReadKey();
                }
            }
        }

        static void ViewApplications(Worker worker, Database db)
        {
            Console.Clear();
            var myApps = db.Applications.Where(a => a.WorkerId == worker.Id).ToList();
            if (!myApps.Any()) Console.WriteLine("Hec bir muracietiniz yoxdur.");

            foreach (var app in myApps)
            {
                var vac = db.Employers.SelectMany(e => e.Vacancies).FirstOrDefault(v => v.Id == app.VacancyId);
                Console.WriteLine($"Vakansiya: {vac?.Title ?? "Silinib"} | Tarix: {app.AppliedAt:d} | Status: {app.Status}");
            }
            Console.ReadKey();
        }

        static void ShowEmployerMenu(Employer employer, Database db, DatabaseService dbService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--- EMPLOYER PANEL: {employer.Name} ---");
                Console.WriteLine("1. Vakansiya İdareetmesi (CRUD)");
                Console.WriteLine("2. Gelen Muracietleri Gor və Değerlendir");
                Console.WriteLine("3. Bildirisler");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim: ");
                string choice = Console.ReadLine();

                if (choice == "1") ManageEmployerVacancies(employer, db, dbService);
                else if (choice == "2") ReviewApplications(employer, db, dbService);
                else if (choice == "3") ShowNotifications(employer);
                else if (choice == "0") break;
            }
        }

        static void ManageEmployerVacancies(Employer employer, Database db, DatabaseService dbService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== VAKANSİYA İDAREETMESİ (CRUD) ===");
                Console.WriteLine("1. Vakansiyalarima Bax");
                Console.WriteLine("2. Yeni Vakansiya Yarad");
                Console.WriteLine("3. Vakansiya Yenile (Update)");
                Console.WriteLine("4. Vakansiya Sil/Deaktiv Et (Delete)");
                Console.WriteLine("0. Geri");
                Console.Write("Secim: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    if (!employer.Vacancies.Any()) Console.WriteLine("Vakansiyaniz yoxdur.");
                    else
                    {
                        for (int i = 0; i < employer.Vacancies.Count; i++)
                        {
                            var v = employer.Vacancies[i];
                            Console.WriteLine($"[{i + 1}] Title: {v.Title} | Maas: {v.Salary} | Status: {(v.IsActive ? "Aktiv" : "Passiv")}");
                        }
                    }
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    Vacancy v = new Vacancy
                    {
                        EmployerId = employer.Id,
                        Title = InputValidator.ReadString("Basliq: "),
                        Description = InputValidator.ReadString("Tesvir: "),
                        RequiredSpecialization = InputValidator.ReadString("Teleb olunan ixtisas: "),
                        Salary = InputValidator.ReadSalary("Maas: ")
                    };

                    employer.Vacancies.Add(v);
                    dbService.SaveData(db);
                    Console.WriteLine("Vakansiya yaradildi!");
                    Console.ReadKey();
                }
                else if (choice == "3")
                {
                    if (!employer.Vacancies.Any()) { Console.WriteLine("Vakansiya yoxdur."); Console.ReadKey(); continue; }
                    for (int i = 0; i < employer.Vacancies.Count; i++)
                        Console.WriteLine($"[{i + 1}] {employer.Vacancies[i].Title}");

                    Console.Write("Yenilemek istediyiniz vakansiya N: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= employer.Vacancies.Count)
                    {
                        var v = employer.Vacancies[idx - 1];
                        v.Title = InputValidator.ReadString("Yeni Basliq: ");
                        v.Salary = InputValidator.ReadSalary("Yeni Maas: ");
                        dbService.SaveData(db);
                        Console.WriteLine("Vakansiya yenilendi!");
                    }
                    Console.ReadKey();
                }
                else if (choice == "4")
                {
                    if (!employer.Vacancies.Any()) { Console.WriteLine("Vakansiya yoxdur."); Console.ReadKey(); continue; }
                    for (int i = 0; i < employer.Vacancies.Count; i++)
                        Console.WriteLine($"[{i + 1}] {employer.Vacancies[i].Title}");

                    Console.Write("Silmek istediyiniz vakansiya N: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= employer.Vacancies.Count)
                    {
                        employer.Vacancies.RemoveAt(idx - 1);
                        dbService.SaveData(db);
                        Console.WriteLine("Vakansiya silindi!");
                    }
                    Console.ReadKey();
                }
                else if (choice == "0") break;
            }
        }

        static void ReviewApplications(Employer employer, Database db, DatabaseService dbService)
        {
            Console.Clear();
            var empVacancyIds = employer.Vacancies.Select(v => v.Id).ToList();
            var pendingApps = db.Applications.Where(a => empVacancyIds.Contains(a.VacancyId) && a.Status == "Gozlemede").ToList();

            if (!pendingApps.Any()) { Console.WriteLine("Gozleyen muraciet yoxdur."); Console.ReadKey(); return; }

            for (int i = 0; i < pendingApps.Count; i++)
            {
                var app = pendingApps[i];
                var worker = db.Workers.FirstOrDefault(w => w.Id == app.WorkerId);
                var cv = worker?.CVs.FirstOrDefault(c => c.Id == app.CVId);
                var vac = employer.Vacancies.FirstOrDefault(v => v.Id == app.VacancyId);

                Console.WriteLine($"[{i + 1}] Vakansiya: {vac?.Title} | Namized: {worker?.Name} {worker?.Surname} | Ixtisas: {cv?.Specialization} | Bal: {cv?.UniversityScore}");
            }

            Console.Write("Qerar vermek istediyiniz muraciet N: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= pendingApps.Count)
            {
                var selectedApp = pendingApps[idx - 1];
                Console.WriteLine("1. Qebul et\n2. İmtina et");
                string decision = Console.ReadLine();

                if (decision == "1")
                {
                    selectedApp.Status = "Qebul edildi";
                    NotificationService.SendNotification(selectedApp.WorkerId.ToString(), "Tebrikler! Muracietiniz qebul olundu.");
                }
                else if (decision == "2")
                {
                    selectedApp.Status = "İmtina edildi";
                    NotificationService.SendNotification(selectedApp.WorkerId.ToString(), "Teessf ki, muracietiniz imtina edildi.");
                }

                dbService.SaveData(db);
                Console.WriteLine("Qerar yaddasda saxlanildi!");
                Console.ReadKey();
            }
        }

        static void ShowNotifications(User user)
        {
            Console.Clear();
            Console.WriteLine("=== BİLDİRİŞLƏR ===");
            if (!user.Notifications.Any()) Console.WriteLine("Bildiris yoxdur.");
            foreach (var notif in user.Notifications)
            {
                Console.WriteLine(notif);
            }
            Console.ReadKey();
        }
    }
}
