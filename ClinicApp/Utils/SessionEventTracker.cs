using System.Text;
using ClinicApp.Events;

namespace ClinicApp.Utils
{
    public class SessionEventTracker
    {
        private readonly Clinic _clinic;

        public int PatientsAdded { get; private set; }
        public int AppointmentsBooked { get; private set; }
        public int UrgentBooked { get; private set; }
        public int AppointmentsCancelled { get; private set; }
        public int AppointmentsCompleted { get; private set; }
        public int PaymentsReceived { get; private set; }
        public int PlansCompleted { get; private set; }

        public SessionEventTracker(Clinic clinic)
        {
            _clinic = clinic;
        }

        public void OnPatientAdded(object? sender, PatientEventArgs e)
        {
            PatientsAdded++;
        }

        public void OnAppointmentBooked(object? sender, AppointmentEventArgs e)
        {
            AppointmentsBooked++;
        }

        public void OnUrgentBooked(object? sender, AppointmentEventArgs e)
        {
            UrgentBooked++;
        }

        public void OnAppointmentCancelled(object? sender, AppointmentEventArgs e)
        {
            AppointmentsCancelled++;

            // слот звільнився: якщо черга не порожня — повідомляємо, хто наступний (без видалення з черги)
            if (_clinic.WaitingRoom.Count > 0)
            {
                Console.WriteLine($"[ЧЕРГА] Слот звільнився. Наступний: {_clinic.WaitingRoom.Peek().FullName}");
            }
        }

        public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
        {
            AppointmentsCompleted++;
        }

        public void OnPaymentReceived(object? sender, PaymentEventArgs e)
        {
            PaymentsReceived++;
        }

        public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
        {
            PlansCompleted++;
        }

        public void PrintSummary()
        {
            Console.WriteLine(BuildSummary());
        }

        public void SaveSummary(string path = "session_summary.txt")
        {
            string text = $"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}{Environment.NewLine}{BuildSummary()}";
            File.WriteAllText(path, text, Encoding.UTF8);
        }

        private string BuildSummary()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Підсумок сесії ===");
            sb.AppendLine($"{"Пацієнтів додано:",-20}{PatientsAdded}");
            sb.AppendLine($"{"Записів створено:",-20}{AppointmentsBooked} (термінових: {UrgentBooked})");
            sb.AppendLine($"{"Скасовано:",-20}{AppointmentsCancelled}");
            sb.AppendLine($"{"Завершено:",-20}{AppointmentsCompleted}");
            sb.AppendLine($"{"Оплат:",-20}{PaymentsReceived}");
            sb.Append($"{"Планів завершено:",-20}{PlansCompleted}");
            return sb.ToString();
        }
    }
}