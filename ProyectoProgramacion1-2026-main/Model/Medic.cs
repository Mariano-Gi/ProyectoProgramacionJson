using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MedicalScheduling
{
    public class Medic : Person, INotifiable, IAvailable, IReportable
    {
        public string Speciality { get; set; }
        [JsonIgnore]
        public List<Appointment> Appointments { get; set; }
        [JsonIgnore]
        public List<Appointment> SeeReports { get; set; }
        public List<Specialty> Specialties { get; set; }
        public Office Office { get; set; }
        public List<DateTime> AvailableSlots { get; set; }

public Medic() : base(0, "", "", "")
    {
        Speciality = "";
        Appointments = new List<Appointment>();
        SeeReports = new List<Appointment>();
        Specialties = new List<Specialty>();
        Office = new Office();
        AvailableSlots = new List<DateTime>();
    }
        public Medic(int id, string name, string email, string phoneNumber, string speciality) : base(id, name, email, phoneNumber)
        {
            Speciality = speciality;
            Appointments = new List<Appointment>();
            SeeReports = new List<Appointment>();
            Specialties = new List<Specialty>();
            Office = new Office();
            AvailableSlots = new List<DateTime>();
        }

        public void Notify(string message)
        {
            Console.WriteLine($"Notification for Dr. {Name}: {message}");
        }

        public virtual bool IsAvailable(DateTime date)
        {
            if (!AvailableSlots.Contains(date))
                return false;

            // Un slot no está disponible si ya existe una cita pendiente o confirmada en esa fecha.
            return !Appointments.Any(a => a.Date == date && (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed));
        }

        public List<DateTime> GetFreeSlots()
        {
            return AvailableSlots
                .Where(slot => slot > DateTime.Now && !Appointments.Any(a => a.Date == slot && a.Status == AppointmentStatus.Pending))
                .OrderBy(slot => slot)
                .ToList();
        }

        public bool AddSlot(DateTime slot)
        {
            if (slot <= DateTime.Now || AvailableSlots.Contains(slot))
                return false;

            AvailableSlots.Add(slot);
            return true;
        }

        public string GenerateReport()
        {
            return $"Dr. {Name} - Speciality: {Speciality} - Total Appointments: {Appointments.Count}";
        }

        public void SeeRecords(Pacient pacient)
        {
            var records = pacient.Record.Appointments;
            Console.WriteLine($"Medical Records for {pacient.Name}:");
            foreach (var record in records)
            {
                Console.WriteLine($"- {record.Date}: Appointment with Dr. {record.Medic?.Name}");
            }
        }
    }
}