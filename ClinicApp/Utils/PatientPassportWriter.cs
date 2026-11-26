using System.Text;
using ClinicApp.Events;
using ClinicApp.Models;

namespace ClinicApp.Utils
{
    public class PatientPassportWriter
    {
        private readonly Clinic _clinic;
        private readonly string _baseDir;

        public PatientPassportWriter(Clinic clinic, string baseDir = "patients")
        {
            _clinic = clinic;
            _baseDir = baseDir;
            Directory.CreateDirectory(_baseDir);
        }

        public void OnPatientAdded(object? sender, PatientEventArgs e)
        {
            WritePassport(e.PatientId);
        }

        public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
        {
            WritePassport(e.PatientId);
        }

        public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
        {
            WritePassport(e.PatientId);
        }

        private void WritePassport(int patientId)
        {
            Patient? patient = _clinic.Patients.FindById(patientId);
            if (patient == null)
                return;

            string path = Path.Combine(_baseDir, $"passport_{patientId}.txt");

            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine($"=== Паспорт пацієнта #{patient.Id} ===");
                writer.WriteLine($"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine();

                writer.WriteLine($"Ім'я: {patient.FullName}");
                writer.WriteLine($"Дата народження: {patient.DateOfBirth:dd.MM.yyyy} ({ClinicFormatter.FormatAge(patient.Age)})");
                writer.WriteLine($"Група крові: {ClinicFormatter.FormatBloodType(patient.BloodType)}   Телефон: {ClinicFormatter.FormatPhone(patient.Phone)}");
                writer.WriteLine();

                Diagnosis[] diagnoses = _clinic.MedicalRecords.GetDiagnoses(patientId);
                writer.WriteLine("-- Діагнози --");
                if (diagnoses.Length == 0)
                    writer.WriteLine("(немає)");
                for (int i = 0; i < diagnoses.Length; i++)
                    writer.WriteLine(diagnoses[i].GetSummary());

                LabResult[] labs = _clinic.MedicalRecords.GetLabResults(patientId);
                writer.WriteLine("-- Аналізи --");
                if (labs.Length == 0)
                    writer.WriteLine("(немає)");
                for (int i = 0; i < labs.Length; i++)
                    writer.WriteLine(labs[i].GetSummary());

                Prescription[] prescriptions = _clinic.MedicalRecords.GetPrescriptions(patientId);
                writer.WriteLine("-- Рецепти --");
                if (prescriptions.Length == 0)
                    writer.WriteLine("(немає)");
                for (int i = 0; i < prescriptions.Length; i++)
                    writer.WriteLine(prescriptions[i].GetSummary());
                writer.WriteLine();

                Appointment[] appointments = _clinic.Appointments.GetByPatient(patientId);
                writer.WriteLine("-- Записи --");
                if (appointments.Length == 0)
                    writer.WriteLine("(немає)");
                for (int i = 0; i < appointments.Length; i++)
                {
                    Appointment a = appointments[i];
                    writer.WriteLine($"[{a.Id}] {a.GetDescription()} | {a.ScheduledAt:dd.MM.yyyy HH:mm} | {a.Status} | {a.GetCost():F2} грн");
                }
                writer.WriteLine();

                TreatmentPlan[] plans = _clinic.TreatmentPlans.GetByPatient(patientId);
                writer.WriteLine("-- Плани лікування --");
                if (plans.Length == 0)
                    writer.WriteLine("(немає)");
                for (int i = 0; i < plans.Length; i++)
                    writer.WriteLine($"[{plans[i].Id}] {plans[i].Diagnosis} | {plans[i].DurationDays} днів | {plans[i].Status}");
                writer.WriteLine();

                writer.WriteLine($"Заборгованість: {_clinic.Billing.GetPatientDebt(patientId):F2} грн");
            }
        }
    }
}