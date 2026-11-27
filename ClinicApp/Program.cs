using ClinicApp;
using ClinicApp.Attributes;
using ClinicApp.Comparators;
using ClinicApp.Enums;
using ClinicApp.Extensions;
using ClinicApp.Interfaces;
using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;
using System.Globalization;
using System.Reflection;

Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Clinic clinic = new Clinic("Медична Клініка");

clinic.Patients.Add(new Patient("Олександр", "Коваленко", new DateTime(1990, 5, 14), BloodType.APositive, "0971112233", "kovalenko@gmail.com"));
clinic.Patients.Add(new Patient("Марія", "Шевченко", new DateTime(2003, 11, 28), BloodType.ONegative, "0504445566", "m.shevchenko@gmail.com"));
clinic.Patients.Add(new Patient("Іван", "Бондаренко", new DateTime(1978, 3, 2), BloodType.BPositive, "0637778899", "i.bond@gmail.com"));

clinic.Doctors.Add(new Doctor("Андрій", "Мельник", Speciality.Cardiology, "LIC-1001", "0671110001", new WorkSchedule(8, 16)));
clinic.Doctors.Add(new Doctor("Олена", "Ткаченко", Speciality.General, "LIC-1002", "0671110002", new WorkSchedule(9, 17)));
clinic.Doctors.Add(new Doctor("Сергій", "Кравченко", Speciality.Surgery, "LIC-1003", "0671110003", new WorkSchedule(10, 18)));

clinic.Appointments.Book(1, 1, DateTime.Now.AddDays(1).AddHours(2), 30);
clinic.Appointments.Book(1, 1, DateTime.Now.AddDays(2).AddHours(4), 45);
clinic.Appointments.Book(1, 1, DateTime.Now.AddDays(3).AddHours(1), 60);
clinic.Appointments.BookUrgent(1, 1, DateTime.Now.AddDays(2).AddHours(6), "", 45);
clinic.Appointments.BookSpecialist(1, 1, DateTime.Now.AddDays(3).AddHours(3), "", 60);

clinic.MedicalRecords.Add(new Diagnosis(1, 1, DateTime.Today.AddDays(-30), "I10", "Гіпертонічна хвороба", isChronic: true));
clinic.MedicalRecords.Add(new Diagnosis(1, 1, DateTime.Today.AddDays(-5), "J06.9", "Гострий ринофарингіт", isChronic: false));

clinic.MedicalRecords.Add(new LabResult(1, 1, DateTime.Today.AddDays(-10), "Гемоглобін", 145.0, "г/л", "120-160", isNormal: true));
clinic.MedicalRecords.Add(new LabResult(1, 1, DateTime.Today.AddDays(-10), "Холестерин", 6.2, "ммоль/л", "< 5.2", isNormal: false));

clinic.MedicalRecords.Add(new Prescription(1, 1, DateTime.Today.AddDays(-5), "Лізиноприл", "10 мг", 30, "вранці"));

clinic.MedicalRecords.Add(new Prescription(2, 1, DateTime.Today.AddDays(-40), "Ібупрофен", "400 мг", 10, "після їжі"));
clinic.MedicalRecords.Add(new Diagnosis(2, 2, DateTime.Today.AddDays(-15), "E11", "Цукровий діабет 2 типу", isChronic: true));
clinic.MedicalRecords.Add(new LabResult(2, 2, DateTime.Today.AddDays(-15), "Глюкоза", 120.0, "мг/л", "70-126", isNormal: true));

clinic.MedicalRecords.Add(new LabResult(3, 2, DateTime.Today.AddDays(-3), "Гемоглобін", 150.0, "г/л", "120-160", isNormal: true));
clinic.MedicalRecords.Add(new LabResult(3, 2, DateTime.Today.AddDays(-2), "Загальний білок", 70.0, "г/л", "64-83", isNormal: true));


if (clinic.Session.Exists())
{
    Console.Write("Знайдено збережену сесію. Завантажити? (y/n): ");
    string loadAnswer = (Console.ReadLine() ?? "").Trim().ToLower();
    if (loadAnswer == "y")
    {
        int loaded = clinic.Session.Load(clinic);
        Console.WriteLine($"Завантажено {loaded} пацієнтів.");
        clinic.Logger.LogInfo($"Завантажено сесію: {loaded} пацієнтів");
    }
}



ShowMainMenu(clinic);
static void ShowMainMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("┌──────────────────────────────────────────────┐");
        Console.WriteLine("│               МЕДИЧНА КЛІНІКА                │");
        Console.WriteLine("├──────────────────────────────────────────────┤");
        Console.WriteLine("│ 1. Пацієнти       — реєстрація, пошук        │");
        Console.WriteLine("│ 2. Лікарі         — персонал, розклад        │");
        Console.WriteLine("│ 3. Записи         — прийоми, скасування      │");
        Console.WriteLine("│ 4. Медична картка — діагнози, рецепти        │");
        Console.WriteLine("│ 5. Рахунки        — оплата, борги            │");
        Console.WriteLine("│ 6. Черга          — очікування, прийом       │");
        Console.WriteLine("│ 7. Звіт           — загальна статистика      │");
        Console.WriteLine("│ 8. Аналітика      — статистика, рейтинги     │");
        Console.WriteLine("│ 9. Плани          — рефлексія, атрибути      │");
        Console.WriteLine("│ 10. Файли         — журнал, очищення         │");
        Console.WriteLine("│ 11. Звіти         — звіти, статистика        │");
        Console.WriteLine("│ 12. Фільтри       — Func, Action, Pipeline   │");
        Console.WriteLine("│ 0. Вийти                                     │");
        Console.WriteLine("└──────────────────────────────────────────────┘");
        Console.Write("Оберіть розділ: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                ShowPatientMenu(clinic);
                break;

            case "2":
                ShowDoctorMenu(clinic);
                break;

            case "3":
                ShowAppointmentMenu(clinic);
                break;

            case "4":
                ShowMedicalRecordsMenu(clinic);
                break;

            case "5":
                ShowBillingsMenu(clinic);
                break;

            case "6":
                WaitingRoomMenu(clinic);
                break;

            case "7":
                clinic.GenerateReport();
                break;

            case "8":
                AnalyticsMenu(clinic);
                break;

            case "9":
                ShowTreatmentPlansMenu(clinic);
                break;

            case "10":
                FilesMenu(clinic);
                break;

            case "11":
                ReportsMenu(clinic);
                break;

            case "12":
                FunctionalMenu(clinic);
                break;

            case "0":
                Console.Write("Зберегти сесію? (y/n): ");
                string saveAnswer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (saveAnswer == "y")
                {
                    clinic.Session.Save(clinic);
                    Console.WriteLine("Сесію збережено.");
                    clinic.Logger.LogInfo("Сесію збережено");
                }
                Console.WriteLine("Завершення роботи програми...");
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void PrintAppointmentLine(Appointment a)
{
    Console.WriteLine($"[{a.Id}] {a.GetDescription()} | {a.GetCost():F2} грн");
}

static void FunctionalMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n── Фільтри ──────────────────");
        Console.WriteLine("  1. Неоплачені прийоми і загальна сума");
        Console.WriteLine("  2. Майбутні записи дорожчі за N грн");
        Console.WriteLine("  3. Повнолітні пацієнти");
        Console.WriteLine("  4. Лікарі з хоч одним записом");
        Console.WriteLine("  5. Термінові і майбутні");
        Console.WriteLine("  6. Термінові або прострочені");
        Console.WriteLine("  7. Дві дії над кожним записом");
        Console.WriteLine("  8. Повний пайплайн");
        Console.WriteLine("  0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";
        Appointment[] all = clinic.Appointments.GetAll();

        switch (choice)
        {
            case "1":
                {
                    Appointment[] unpaid = all.Unpaid().ToArray();
                    if (unpaid.Length == 0)
                    {
                        Console.WriteLine("Немає неоплачених прийомів.");
                    }
                    foreach (Appointment a in unpaid)
                    {
                        PrintAppointmentLine(a);
                    }
                    Console.WriteLine($"Загальна сума: {unpaid.TotalCost():F2} грн");
                    break;
                }

            case "2":
                {
                    Console.Write("Поріг, грн: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal minCost))
                    {
                        Appointment[] result = all.Upcoming().CostAbove(minCost).ToArray();
                        if (result.Length == 0)
                        {
                            Console.WriteLine("Записів не знайдено.");
                        }
                        foreach (Appointment a in result)
                        {
                            PrintAppointmentLine(a);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введено некоректне число!");
                    }
                    break;
                }

            case "3":
                {
                    Patient[] adults = clinic.Patients.GetAll().Adults().ToArray();
                    if (adults.Length == 0)
                    {
                        Console.WriteLine("Повнолітніх пацієнтів немає.");
                    }
                    foreach (Patient p in adults)
                    {
                        Console.WriteLine(p);
                    }
                    break;
                }

            case "4":
                {
                    Doctor[] busy = clinic.Doctors.GetAll().WithAppointments(all).ToArray();
                    if (busy.Length == 0)
                    {
                        Console.WriteLine("Лікарів із записами немає.");
                    }
                    foreach (Doctor d in busy)
                    {
                        Console.WriteLine(d);
                    }
                    break;
                }

            case "5":
                {
                    AppointmentFilter filter = new AppointmentFilter()
                        .Add(a => a is UrgentAppointment)
                        .And(a => a.IsUpcoming);

                    Appointment[] result = filter.Apply(all).ToArray();
                    if (result.Length == 0)
                    {
                        Console.WriteLine("Записів не знайдено.");
                    }
                    foreach (Appointment a in result)
                    {
                        PrintAppointmentLine(a);
                    }
                    break;
                }

            case "6":
                {
                    AppointmentFilter filter = new AppointmentFilter()
                        .Add(a => a is UrgentAppointment)
                        .Or(a => a.ScheduledAt < DateTime.Now && !a.IsCancelled && !a.IsPaid);

                    Appointment[] result = filter.Apply(all).ToArray();
                    if (result.Length == 0)
                    {
                        Console.WriteLine("Записів не знайдено.");
                    }
                    foreach (Appointment a in result)
                    {
                        PrintAppointmentLine(a);
                    }
                    break;
                }

            case "7":
                {
                    AppointmentProcessor processor = new AppointmentProcessor()
                        .Combine(
                            a => PrintAppointmentLine(a),
                            a => clinic.Logger.LogInfo($"Оброблено запис #{a.Id}: {a.GetDescription()}"));

                    processor.Execute(all);
                    break;
                }

            case "8":
                {
                    clinic.Pipeline.Reset();

                    int count = clinic.Pipeline
                        .Filter(a => !a.IsPaid)
                        .Filter(a => a.IsUpcoming)
                        .Then(a => PrintAppointmentLine(a))
                        .Execute(all);

                    Console.WriteLine($"Оброблено: {count} записів.");
                    break;
                }

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ReportsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n── Звіти ──────────────────");
        Console.WriteLine("  1. Спеціальності");
        Console.WriteLine("  2. Найзавантаженіший лікар");
        Console.WriteLine("  3. Пацієнти з кількома візитами");
        Console.WriteLine("  4. Топ-3 лікарів за виручкою");
        Console.WriteLine("  5. Чи є термінові записи");
        Console.WriteLine("  6. Активні спеціальності");
        Console.WriteLine("  7. Виручка по місяцях");
        Console.WriteLine("  0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                foreach (SpecialityReport report in clinic.Reports.GetSpecialityStats())
                {
                    Console.WriteLine(report);
                }
                break;

            case "2":
                string? busiest = clinic.Reports.FindBusiestDoctorName();
                Console.WriteLine(busiest ?? "Немає лікарів");
                break;

            case "3":
                Console.Write("Мінімальна кількість візитів: ");
                if (int.TryParse(Console.ReadLine(), out int minVisits))
                {
                    int number = 1;
                    foreach (string name in clinic.Reports.GetPatientsWithMultipleVisits(minVisits))
                    {
                        Console.WriteLine($"  {number}. {name}");
                        number++;
                    }
                    if (number == 1)
                    {
                        Console.WriteLine("Таких пацієнтів немає.");
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "4":
                int place = 1;
                foreach (DoctorStats stats in clinic.Reports.GetTopEarners(3))
                {
                    Console.WriteLine($"  {place}. {stats.FullName} — {stats.TotalRevenue:F2} грн");
                    place++;
                }
                break;

            case "5":
                Console.WriteLine(clinic.Reports.HasAnyUrgentAppointments() ? "Так" : "Ні");
                break;

            case "6":
                foreach (Speciality speciality in clinic.Reports.GetActiveSpecialities())
                {
                    Console.WriteLine($"  {ClinicFormatter.FormatSpeciality(speciality)}");
                }
                break;

            case "7":
                Console.WriteLine("GetMonthlyRevenue():");
                foreach (var month in clinic.Reports.GetMonthlyRevenue())
                {
                    Console.WriteLine($"{month.Year}/{month.Month.ToString("D2")} — {month.Total:F2} грн");
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void FilesMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Файли ──────────────────");
        Console.WriteLine("1. Останні рядки лога");
        Console.WriteLine("2. Очистити лог");
        Console.WriteLine("3. Експортувати всі звіти");
        Console.WriteLine("4. Імпорт пацієнтів з CSV");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("Скільки рядків: ");
                if (int.TryParse(Console.ReadLine(), out int n))
                {
                    string[] lines = clinic.Logger.GetLastLines(n);
                    if (lines.Length == 0)
                    {
                        Console.WriteLine("Лог порожній або файлу немає.");
                    }
                    else
                    {
                        for (int i = 0; i < lines.Length; i++)
                            Console.WriteLine(lines[i]);
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "2":
                clinic.Logger.Clear();
                Console.WriteLine("Лог очищено.");
                break;
                
            case "3":
                string[] paths = clinic.Exporter.ExportAll();
                for (int i = 0; i < paths.Length; i++)
                    Console.WriteLine(paths[i]);
                clinic.Logger.LogInfo("Експортовано всі звіти");
                break;

            case "4":
                Console.Write("Шлях до CSV-файлу: ");
                string csvPath = (Console.ReadLine() ?? "").Trim().Trim('"');
                ImportResult importResult = clinic.Importer.ImportPatients(clinic, csvPath);
                importResult.Print();
                clinic.Logger.LogInfo($"Імпорт CSV: імпортовано {importResult.Imported}, пропущено {importResult.Skipped}");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ShowTreatmentPlansMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n── Плани лікування ──────────");
        Console.WriteLine("  1. Показати всі плани");
        Console.WriteLine("  2. Додати план лікування");
        Console.WriteLine("  3. Плани пацієнта");
        Console.WriteLine("  4. Активувати план");
        Console.WriteLine("  5. Завершити план");
        Console.WriteLine("  6. Скасувати план");
        Console.WriteLine("  7. Інформація про тип TreatmentPlan");
        Console.WriteLine("  0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                PrintPlans(clinic.TreatmentPlans.GetAll());
                break;

            case "2":
                TreatmentPlan newPlan = FormBuilder.Build<TreatmentPlan>();
                if (clinic.TreatmentPlans.Add(newPlan))
                    Console.WriteLine("План додано.");
                break;

            case "3":
                Console.Write("ID пацієнта: ");
                if (int.TryParse(Console.ReadLine(), out int patientId))
                    PrintPlans(clinic.TreatmentPlans.GetByPatient(patientId));
                else
                    Console.WriteLine("Помилка: введено некоректне число!");
                break;

            case "4":
            case "5":
            case "6":
                Console.Write("ID плану: ");
                if (!int.TryParse(Console.ReadLine(), out int planId))
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                    break;
                }

                TreatmentPlan? plan = clinic.TreatmentPlans.GetById(planId);
                if (plan == null)
                {
                    Console.WriteLine("План не знайдено.");
                    break;
                }

                bool ok;
                if (choice == "4") ok = plan.Activate();
                else if (choice == "5") ok = plan.Complete();
                else ok = plan.Cancel();

                Console.WriteLine(ok
                    ? $"Статус плану [{plan.Id}]: {plan.Status}"
                    : "Перехід неможливий для поточного статусу.");
                break;

            case "7":
                ModelValidator.PrintInfo(typeof(TreatmentPlan));
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static List<DoctorStats> CollectDoctorStats(Clinic clinic)
{
    List<DoctorStats> list = new List<DoctorStats>();
    foreach (DoctorStats s in clinic.Analytics.ComputeDoctorStats())
    {
        list.Add(s);
    }
    return list;
}

static List<PatientStats> CollectPatientStats(Clinic clinic)
{
    List<PatientStats> list = new List<PatientStats>();
    foreach (PatientStats s in clinic.Analytics.ComputePatientStats())
    {
        list.Add(s);
    }
    return list;
}

static void AnalyticsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Аналітика ──────────────────");
        Console.WriteLine("1. Лікарі за навантаженням");
        Console.WriteLine("2. Лікарі за виручкою");
        Console.WriteLine("3. Лікарі за іменем");
        Console.WriteLine("4. Пацієнти за кількістю візитів");
        Console.WriteLine("5. Пацієнти за витратами");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                {
                    List<DoctorStats> list = CollectDoctorStats(clinic);
                    list.Sort();
                    PrintStats(list);
                    break;
                }

            case "2":
                {
                    List<DoctorStats> list = CollectDoctorStats(clinic);
                    list.Sort(new DoctorStatsByRevenue());
                    PrintStats(list);
                    break;
                }

            case "3":
                {
                    List<DoctorStats> list = CollectDoctorStats(clinic);
                    list.Sort(new DoctorStatsByName());
                    PrintStats(list);
                    break;
                }

            case "4":
                {
                    List<PatientStats> list = CollectPatientStats(clinic);
                    list.Sort();
                    PrintStats(list);
                    break;
                }

            case "5":
                {
                    List<PatientStats> list = CollectPatientStats(clinic);
                    list.Sort(new PatientStatsBySpent());
                    PrintStats(list);
                    break;
                }

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void PrintStats<T>(List<T> list)
{
    if (list.Count == 0)
    {
        Console.WriteLine("Даних немає.");
        return;
    }

    for (int i = 0; i < list.Count; i++)
    {
        Console.WriteLine(list[i]);
    }
}

static void PrintPlans(TreatmentPlan[] plans)
{
    if (plans.Length == 0)
    {
        Console.WriteLine("Планів немає.");
        return;
    }

    for (int i = 0; i < plans.Length; i++)
    {
        Console.WriteLine($"[{plans[i].Id}] Пацієнт #{plans[i].PatientId} | {plans[i].Diagnosis} | {plans[i].DurationDays} дн. | {plans[i].Status}");
    }
}

static void WaitingRoomMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Черга ──────────────────");
        Console.WriteLine("1. Додати пацієнта до черги");
        Console.WriteLine("2. Прийняти першого");
        Console.WriteLine("3. Хто перший?");
        Console.WriteLine("4. Переглянути всю чергу");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("ID пацієнта: ");
                if (int.TryParse(Console.ReadLine(), out int patientId))
                {
                    Patient? patient = clinic.Patients.FindById(patientId);
                    if (patient == null)
                    {
                        Console.WriteLine("Пацієнта не знайдено.");
                    }
                    else
                    {
                        clinic.WaitingRoom.Enqueue(patient);
                        Console.WriteLine($"Пацієнта {patient.FullName} додано до черги. Позиція: {clinic.WaitingRoom.Count}.");
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "2":
                try
                {
                    Patient accepted = clinic.WaitingRoom.Dequeue();
                    Console.WriteLine($"Прийнято: {accepted.FullName}. У черзі лишилось: {clinic.WaitingRoom.Count}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;

            case "3":
                try
                {
                    Patient first = clinic.WaitingRoom.Peek();
                    Console.WriteLine($"Перший у черзі: {first.FullName}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;

            case "4":
                Patient[] queue = clinic.WaitingRoom.ToArray();
                if (queue.Length == 0)
                {
                    Console.WriteLine("Черга порожня.");
                }
                else
                {
                    Console.WriteLine($"=== Черга ({queue.Length}) ===");
                    for (int i = 0; i < queue.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {queue[i].FullName}");
                    }
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ShowBillingsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Рахунки ──────────────────");
        Console.WriteLine("1. Борги пацієнта");
        Console.WriteLine("2. Всі неоплачені записи");
        Console.WriteLine("3. Оплатити запис");
        Console.WriteLine("4. Загальний борг клініки");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("ID пацієнта: ");
                if (int.TryParse(Console.ReadLine(), out int patientId))
                {
                    IPayable[] unpaid = clinic.Billing.GetUnpaidByPatient(patientId);

                    Console.WriteLine($"Неоплачені записи пацієнта #{patientId}:");
                    clinic.Billing.DisplayUnpaid(unpaid);
                    Console.WriteLine($"Борг: {clinic.Billing.GetPatientDebt(patientId):F2} грн");
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "2":
                IPayable[] allUnpaid = clinic.Billing.GetAllUnpaid();
                clinic.Billing.DisplayUnpaid(allUnpaid);
                break;

            case "3":
                Console.Write("ID запису для оплати: ");
                if (int.TryParse(Console.ReadLine(), out int appointmentId))
                {
                    if (clinic.Billing.PayAppointment(appointmentId))
                    {
                        Console.WriteLine($"Запис [{appointmentId}] оплачено.");
                        clinic.Logger.LogInfo($"Запис #{appointmentId} оплачено");
                    }
                    else
                    {
                        Console.WriteLine("Не вдалося оплатити: запис не знайдено, вже оплачено або скасовано.");
                        clinic.Logger.LogWarning($"Не вдалося оплатити запис #{appointmentId}");
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "4":
                Console.WriteLine($"Загальний борг по клініці: {clinic.Billing.GetTotalDebt():F2} грн");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ShowMedicalRecordsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Медична картка ──────────────────");
        Console.WriteLine("1. Картка пацієнта");
        Console.WriteLine("2. Усі записи пацієнта");
        Console.WriteLine("3. Додати діагноз");
        Console.WriteLine("4. Додати аналіз");
        Console.WriteLine("5. Додати рецепт");
        Console.WriteLine("6. Усі записи лікаря");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                clinic.Patients.DisplayAll();
                Console.Write("Введіть id пацієнта: ");
                string input = Console.ReadLine()!;

                if (int.TryParse(input, out int id))
                {
                    var patient = clinic.Patients.FindById(id);
                    if (patient == null)
                    {
                        Console.WriteLine("Помилка: Пацієнта з таким ID не знайдено!");
                        break;
                    }
                    clinic.MedicalRecords.DisplayPatientSummary(id);
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "2":
                clinic.Patients.DisplayAll();
                Console.Write("Введіть id пацієнта: ");
                if (int.TryParse(Console.ReadLine(), out int patientId))
                {
                    var patient = clinic.Patients.FindById(patientId);
                    if (patient == null)
                    {
                        Console.WriteLine("Помилка: Пацієнта з таким ID не знайдено!");
                        break;
                    }
                    var records = clinic.MedicalRecords.GetByPatientId(patientId);

                    if (records.Length == 0)
                    {
                        Console.WriteLine("У цього пацієнта немає записів.");
                    }
                    else
                    {
                        foreach (var record in records)
                        {
                            Console.WriteLine(record);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "3":
                try
                {
                    clinic.Patients.DisplayAll();
                    Console.Write("ID пацієнта: ");
                    int pId = int.Parse(Console.ReadLine()!);
                    if (clinic.Patients.FindById(pId) == null)
                    {
                        Console.WriteLine("Помилка: Пацієнта з таким ID не знайдено!");
                        break;
                    }

                    clinic.Doctors.DisplayAll();
                    Console.Write("ID доктора: ");
                    int dId = int.Parse(Console.ReadLine()!);
                    if (clinic.Doctors.FindById(dId) == null)
                    {
                        Console.WriteLine("Помилка: Лікаря з таким ID не знайдено!");
                        break;
                    }

                    Console.Write("Код діагнозу(напр. J06.9): ");
                    string code = Console.ReadLine()!;

                    Console.Write("Опис: ");
                    string description = Console.ReadLine()!;

                    Console.Write("Хронічне? (1=так, 0=ні): ");
                    int chronicInput = int.Parse(Console.ReadLine()!);
                    bool isChronic = (chronicInput == 1);

                    Diagnosis diagnosis = new Diagnosis(pId, dId, DateTime.Today, code, description, isChronic);
                    clinic.MedicalRecords.Add(diagnosis);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                    clinic.Logger.LogWarning("Помилка введення: некоректне число");
                }
                break;

            case "4":
                try
                {
                    clinic.Patients.DisplayAll();
                    Console.Write("ID пацієнта: ");
                    int pId = int.Parse(Console.ReadLine()!);
                    if (clinic.Patients.FindById(pId) == null)
                    {
                        Console.WriteLine("Помилка: Пацієнта з таким ID не знайдено!");
                        break;
                    }

                    clinic.Doctors.DisplayAll();
                    Console.Write("ID доктора: ");
                    int dId = int.Parse(Console.ReadLine()!);
                    if (clinic.Doctors.FindById(dId) == null)
                    {
                        Console.WriteLine("Помилка: Лікаря з таким ID не знайдено!");
                        break;
                    }

                    Console.Write("Назва аналізу: ");
                    string testName = Console.ReadLine()!;

                    Console.Write("Значення (число): ");
                    double value = double.Parse(Console.ReadLine()!, NumberStyles.Float, CultureInfo.InvariantCulture);

                    Console.Write("Одиниці виміру: ");
                    string unit = Console.ReadLine()!;

                    Console.Write("Норма (напр. 4.0-9.0): ");
                    string rRange = Console.ReadLine()!;

                    Console.Write("В нормі? (1=так, 0=ні): ");
                    int normalInput = int.Parse(Console.ReadLine()!);
                    bool isNormal = (normalInput == 1);

                    LabResult labResult = new LabResult(pId, dId, DateTime.Today, testName, value, unit, rRange, isNormal);
                    clinic.MedicalRecords.Add(labResult);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: введено некоректне число або формат даних!");
                    clinic.Logger.LogWarning("Помилка введення: некоректне число або формат даних");
                }
                break;

            case "5":
                try
                {
                    clinic.Patients.DisplayAll();
                    Console.Write("ID пацієнта: ");
                    int pId = int.Parse(Console.ReadLine()!);
                    if (clinic.Patients.FindById(pId) == null)
                    {
                        Console.WriteLine("Помилка: Пацієнта з таким ID не знайдено!");
                        break;
                    }

                    clinic.Doctors.DisplayAll();
                    Console.Write("ID доктора: ");
                    int dId = int.Parse(Console.ReadLine()!);
                    if (clinic.Doctors.FindById(dId) == null)
                    {
                        Console.WriteLine("Помилка: Лікаря з таким ID не знайдено!");
                        break;
                    }

                    Console.Write("Препарат: ");
                    string medication = Console.ReadLine()!;

                    Console.Write("Дозування (напр. 10 мг): ");
                    string dosage = Console.ReadLine()!;

                    Console.Write("Кількість днів (ціле): ");
                    int durationDays = int.Parse(Console.ReadLine()!);

                    Console.Write("Інструкція (Enter — пропустити): ");
                    string instructions = Console.ReadLine()!;

                    Prescription prescription = new Prescription(pId, dId, DateTime.Today, medication, dosage, durationDays, instructions);
                    clinic.MedicalRecords.Add(prescription);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                    clinic.Logger.LogWarning("Помилка введення: некоректне число");
                }
                break;

            case "6":
                clinic.Doctors.DisplayAll();
                Console.Write("Введіть id доктора: ");
                if (int.TryParse(Console.ReadLine(), out int doctorId))
                {
                    var doctor = clinic.Doctors.FindById(doctorId);
                    if (doctor == null)
                    {
                        Console.WriteLine("Помилка: Доктора з таким ID не знайдено!");
                        break;
                    }
                    var records = clinic.MedicalRecords.GetByDoctorId(doctorId);

                    if (records.Length == 0)
                    {
                        Console.WriteLine("У цього доктора немає записів.");
                    }
                    else
                    {
                        foreach (var record in records)
                        {
                            Console.WriteLine(record);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: введено некоректне число!");
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ShowPatientMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Управління пацієнтами ──────────────────");
        Console.WriteLine("1. Показати всіх пацієнтів");
        Console.WriteLine("2. Додати нового пацієнта");
        Console.WriteLine("3. Знайти пацієнта за ID");
        Console.WriteLine("4. Знайти пацієнта за ім'ям / прізвищем");
        Console.WriteLine("5. Видалити пацієнта за ID");
        Console.WriteLine("6. Переглянути статистику пацієнтів");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                clinic.Patients.DisplayAll();
                break;

            case "2":
                try
                {
                    Console.Write("Введіть ім'я: ");
                    string firstName = Console.ReadLine()!;

                    Console.Write("Введіть прізвище: ");
                    string lastName = Console.ReadLine()!;

                    Console.Write("Введіть дату народження (РРРР-ММ-ДД): ");
                    DateTime birthDate = DateTime.Parse(Console.ReadLine()!);

                    Console.WriteLine("Оберіть групу крові:");
                    Console.WriteLine("0 - Unknown, 1 - APositive, 2 - ANegative, 3 - BPositive, 4 - BNegative, 5 - ABPositive, 6 - ABNegative, 7 - OPositive, 8 - ONegative");
                    Console.Write("Введіть номер групи крові (0-8): ");
                    int bloodChoice = int.Parse(Console.ReadLine()!);

                    BloodType bloodType = (BloodType)bloodChoice;

                    Console.Write("Введіть номер телефону: ");
                    string phone = Console.ReadLine()!;

                    Console.Write("Введіть email: ");
                    string email = Console.ReadLine()!;

                    Patient newPatient = new Patient(firstName, lastName, birthDate, bloodType, phone, email);
                    clinic.Patients.Add(newPatient);
                    clinic.Logger.LogInfo($"Додано пацієнта: {firstName} {lastName}");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"[Помилка діапазону]: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[Помилка валідації]: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: Введено некоректне число або дату!");
                    clinic.Logger.LogWarning("Помилка введення: некоректне число або дата");
                }
                break;

            case "3":
                Console.Write("Введіть ID пацієнта: ");
                int id = int.Parse(Console.ReadLine()!);
                Patient? p = clinic.Patients.FindById(id);
                if (p != null)
                {
                    Console.WriteLine($"Знайдено: {p}");
                }
                else
                {
                    Console.WriteLine($"Пацієнта з ID {id} не знайдено.");
                }
                break;

            case "4":
                Console.Write("Введіть ім'я або прізвище для пошуку: ");
                string name = Console.ReadLine()!;
                Patient[] found = clinic.Patients.FindByName(name);
                if (found.Length == 0)
                {
                    Console.WriteLine("Пацієнтів не знайдено.");
                }
                else
                {
                    Console.WriteLine($"\nЗнайдено пацієнтів: {found.Length}");
                    for (int i = 0; i < found.Length; i++)
                    {
                        Console.WriteLine(found[i]);
                    }
                }
                break;

            case "5":
                Console.Write("Введіть ID пацієнта для видалення: ");
                int removeId = int.Parse(Console.ReadLine()!);
                if (clinic.Patients.RemoveById(removeId))
                {
                    Console.WriteLine($"Пацієнта з ID {removeId} успішно видалено.");
                }
                else
                {
                    Console.WriteLine($"Не вдалося видалити: пацієнта з ID {removeId} не знайдено.");
                }
                break;

            case "6":
                clinic.Patients.DisplayStats();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ShowDoctorMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Управління лікарями ──────────────────");
        Console.WriteLine("1. Показати всіх лікарів");
        Console.WriteLine("2. Додати нового лікаря");
        Console.WriteLine("3. Знайти лікаря за ID");
        Console.WriteLine("4. Знайти лікарів за спеціальністю");
        Console.WriteLine("5. Вільні години лікаря");
        Console.WriteLine("6. Видалити лікаря за ID");
        Console.WriteLine("7. Переглянути статистику лікарів");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                clinic.Doctors.DisplayAll();
                break;

            case "2":
                try
                {
                    Console.Write("Введіть ім'я: ");
                    string firstName = Console.ReadLine()!;

                    Console.Write("Введіть прізвище: ");
                    string lastName = Console.ReadLine()!;

                    Console.WriteLine("Оберіть спеціальність:");
                    Console.WriteLine("0 - General, 1 - Cardiology, 2 - Neurology, 3 - Pediatrics, 4 - Surgery, 5 - Orthopedics, 6 - Dermatology, 7 - Emergency");
                    Console.Write("Введіть номер спеціальності (0-7): ");
                    int specChoice = int.Parse(Console.ReadLine()!);

                    Speciality speciality = (Speciality)specChoice;

                    Console.Write("Введіть номер ліцензії: ");
                    string licenseNumber = Console.ReadLine()!;

                    Console.Write("Введіть номер телефону: ");
                    string phone = Console.ReadLine()!;

                    Console.Write("Початок робочого дня (година, за замовчуванням 8): ");
                    string startInput = Console.ReadLine()!;
                    int startHour = string.IsNullOrWhiteSpace(startInput) ? 8 : int.Parse(startInput);

                    Console.Write("Кінець робочого дня (година, за замовчуванням 17): ");
                    string endInput = Console.ReadLine()!;
                    int endHour = string.IsNullOrWhiteSpace(endInput) ? 17 : int.Parse(endInput);

                    Doctor newDoctor = new Doctor(firstName, lastName, speciality, licenseNumber, phone, new WorkSchedule(startHour, endHour));
                    clinic.Doctors.Add(newDoctor);
                    clinic.Logger.LogInfo($"Додано лікаря: {firstName} {lastName}");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"[Помилка діапазону]: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[Помилка валідації]: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: Введено некоректне число або дату!");
                    clinic.Logger.LogWarning("Помилка введення: некоректне число або дата");
                }
                break;

            case "3":
                Console.Write("Введіть ID лікаря: ");
                int id = int.Parse(Console.ReadLine()!);
                Doctor? doc = clinic.Doctors.FindById(id);
                if (doc != null)
                {
                    Console.WriteLine($"Знайдено: {doc}");
                }
                else
                {
                    Console.WriteLine($"Лікаря з ID {id} не знайдено.");
                }
                break;

            case "4":
                Console.Write("Введіть спеціальність (General, Cardiology, Surgery...): ");
                string inputSpec = Console.ReadLine()!;

                if (Enum.TryParse<Speciality>(inputSpec, true, out Speciality searchSpec))
                {
                    Doctor[] found = clinic.Doctors.FindBySpeciality(searchSpec);
                    if (found.Length == 0)
                    {
                        Console.WriteLine("Лікарів за цією спеціальністю не знайдено.");
                    }
                    else
                    {
                        Console.WriteLine($"\nЗнайдено лікарів: {found.Length}");
                        for (int i = 0; i < found.Length; i++)
                        {
                            Console.WriteLine(found[i]);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Такої спеціальності не існує.");
                }
                break;

            case "5":
                Console.Write("ID лікаря: ");
                if (int.TryParse(Console.ReadLine(), out int docId))
                {
                    var doctor = clinic.Doctors.FindById(docId);
                    if (doctor == null)
                    {
                        Console.WriteLine("Лікаря не знайдено.");
                        break;
                    }

                    ISchedulable doctorSchedule = doctor;
                    Console.Write("Дата (dd.MM.yyyy): ");
                    string dateStr = Console.ReadLine()!;
                    if (DateTime.TryParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        Console.Write("Скільки слотів: ");
                        if (int.TryParse(Console.ReadLine(), out int slotCount))
                        {
                            try
                            {
                                DateTime[] slots = doctorSchedule.GetAvailableSlots(date, slotCount);
                                for (int i = 0; i < slots.Length; i++)
                                {
                                    Console.WriteLine(slots[i].ToString("HH:mm"));
                                }
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                Console.WriteLine($"Помилка: {ex.Message}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Помилка: невірний формат кількості слотів.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Помилка: невірний формат дати.");
                    }
                }
                else
                {
                    Console.WriteLine("Помилка: невірний формат ID.");
                }
                break;

            case "6":
                Console.Write("Введіть ID лікаря для видалення: ");
                int removeId = int.Parse(Console.ReadLine()!);
                if (clinic.Doctors.Remove(removeId))
                {
                    Console.WriteLine($"Лікаря з ID {removeId} успішно видалено.");
                }
                else
                {
                    Console.WriteLine($"Не вдалося видалити: лікаря з ID {removeId} не знайдено.");
                }
                break;

            case "7":
                clinic.Doctors.DisplayStats();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}

static void ShowAppointmentMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Управління записами ──────────────────");
        Console.WriteLine("1. Створити новий запис");
        Console.WriteLine("2. Скасувати запис");
        Console.WriteLine("3. Завершити прийом");
        Console.WriteLine("4. Переглянути всі майбутні записи");
        Console.WriteLine("5. Переглянути записи за датою");
        Console.WriteLine("6. Переглянути записи пацієнта");
        Console.WriteLine("7. Переглянути записи лікаря");
        Console.WriteLine("8. Скасувати всі записи пацієнта");
        Console.WriteLine("9. За типом прийому");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                try
                {
                    Console.WriteLine("\n=== Список пацієнтів ===");
                    clinic.Patients.DisplayAll();

                    Console.WriteLine("\n=== Список лікарів ===");
                    clinic.Doctors.DisplayAll();

                    Console.Write("\nВведіть ID пацієнта: ");
                    int pId = int.Parse(Console.ReadLine()!);

                    Console.Write("Введіть ID лікаря: ");
                    int dId = int.Parse(Console.ReadLine()!);

                    Console.Write("Введіть дату та час (РРРР-ММ-ДД ГГ:ХХ): ");
                    DateTime dt = DateTime.Parse(Console.ReadLine()!);

                    Console.Write("Введіть тривалість у хвилинах (за замовчуванням 30): ");
                    string durInput = Console.ReadLine()!;
                    int duration = string.IsNullOrWhiteSpace(durInput) ? 30 : int.Parse(durInput);

                    clinic.Appointments.Book(pId, dId, dt, duration);
                    clinic.Logger.LogInfo($"Запис створено: пацієнт #{pId} → лікар #{dId}, {dt:yyyy-MM-dd HH:mm}");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"[Помилка діапазону]: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[Помилка валідації]: {ex.Message}");
                    clinic.Logger.LogWarning($"Помилка введення: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: Введено некоректне число або дату!");
                    clinic.Logger.LogWarning("Помилка введення: некоректне число або дата");
                }
                break;

            case "2":
                Console.Write("Введіть ID запису для скасування: ");
                int cancelId = int.Parse(Console.ReadLine()!);

                Console.Write("Введіть причину скасування (опціонально): ");
                string reason = Console.ReadLine()!;

                clinic.Appointments.Cancel(cancelId, reason);
                if (clinic.Appointments.Cancel(cancelId, reason))
                    clinic.Logger.LogInfo($"Запис #{cancelId} скасовано: {reason}");
                else
                    clinic.Logger.LogWarning($"Не вдалося скасувати запис #{cancelId}");
                break;

            case "3":
                Console.Write("Введіть ID запису для завершення: ");
                int completeId = int.Parse(Console.ReadLine()!);

                clinic.Appointments.Complete(completeId);
                if (clinic.Appointments.Complete(completeId))
                    clinic.Logger.LogInfo($"Запис #{completeId} завершено");
                else
                    clinic.Logger.LogWarning($"Не вдалося завершити запис #{completeId}");
                break;

            case "4":
                Console.WriteLine("\n=== Майбутні записи ===");
                clinic.Appointments.DisplayList(clinic.Appointments.GetUpcoming());
                break;

            case "5":
                Console.Write("Введіть дату (РРРР-ММ-ДД): ");
                DateTime searchDate = DateTime.Parse(Console.ReadLine()!);

                Console.WriteLine($"\n=== Записи на {searchDate:dd.MM.yyyy} ===");
                clinic.Appointments.DisplayList(clinic.Appointments.GetByDate(searchDate));
                break;

            case "6":
                Console.Write("Введіть ID пацієнта: ");
                int searchPId = int.Parse(Console.ReadLine()!);

                Console.WriteLine($"\n=== Записи пацієнта #{searchPId} ===");
                clinic.Appointments.DisplayList(clinic.Appointments.GetByPatient(searchPId));
                break;

            case "7":
                Console.Write("Введіть ID лікаря: ");
                int searchDId = int.Parse(Console.ReadLine()!);

                Console.WriteLine($"\n=== Записи лікаря #{searchDId} ===");
                clinic.Appointments.DisplayList(clinic.Appointments.GetByDoctor(searchDId));
                break;

            case "8":
                Console.Write("ID пацієнта: ");
                if (int.TryParse(Console.ReadLine(), out int patientIdForCancel))
                {
                    Console.Write("Причина (Enter — без причини): ");
                    string Reason = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(Reason)) Reason = "Без причини";

                    var patientAppointments = clinic.Appointments.GetByPatient(patientIdForCancel);
                    int canceledCount = AppointmentManager.CancelAll(patientAppointments, Reason);
                    Console.WriteLine($"Скасовано записів: {canceledCount}");
                    clinic.Logger.LogInfo($"Скасовано записів пацієнта #{patientIdForCancel}: {canceledCount}");
                }
                break;

            case "9":
                Console.WriteLine("\n--- За типом прийому ---");
                Console.WriteLine("1. Термінові");
                Console.WriteLine("2. Консультації спеціаліста");
                Console.WriteLine("3. Звичайні");
                Console.Write("Оберіть: ");

                string subChoice = Console.ReadLine()!;
                Appointment[]? filteredAppointments = subChoice switch
                {
                    "1" => clinic.Appointments.GetUrgent(),
                    "2" => clinic.Appointments.GetSpecialist(),
                    "3" => clinic.Appointments.GetRegular(),
                    _ => null
                };

                if (filteredAppointments == null)
                {
                    Console.WriteLine("Невірний вибір підкатегорії.");
                    break;
                }

                if (filteredAppointments.Length == 0)
                {
                    Console.WriteLine("Записів такого типу не знайдено.");
                }
                else
                {
                    foreach (var app in filteredAppointments)
                    {
                        clinic.Appointments.DisplayAppointment(app);
                    }
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}