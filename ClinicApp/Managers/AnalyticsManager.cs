using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AnalyticsManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;

    public AnalyticsManager(AppointmentManager appointments, DoctorManager doctors, PatientManager patients)
    {
        _appointments = appointments;
        _doctors = doctors;
        _patients = patients;
    }

    public IEnumerable<DoctorStats> ComputeDoctorStats()
    {
        Appointment[] appointments = _appointments.GetAll();

        return _doctors.GetAll().Select(d =>
        {
            Appointment[] mine = appointments.Where(a => a.DoctorId == d.Id).ToArray();

            return new DoctorStats(
                d.Id,
                d.FullName,
                mine.Count(),
                mine.Sum(a => a.GetCost()),
                mine.Any() ? mine.Max(a => a.ScheduledAt) : DateTime.MinValue);
        });
    }

    public IEnumerable<PatientStats> ComputePatientStats()
    {
        Appointment[] appointments = _appointments.GetAll();

        return _patients.GetAll().Select(p =>
        {
            Appointment[] mine = appointments.Where(a => a.PatientId == p.Id).ToArray();

            return new PatientStats(
                p.Id,
                p.FullName,
                mine.Count(),
                mine.Sum(a => a.GetCost()),
                mine.Any() ? mine.Max(a => a.ScheduledAt) : DateTime.MinValue);
        });
    }
}