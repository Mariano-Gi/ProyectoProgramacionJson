using System.Collections.Generic;

namespace MedicalScheduling
{
    public class MedicalRecord
    {
        public List<Appointment> Appointments { get; set; }
        
        public MedicalRecord()
        {
            Appointments = new List<Appointment>();
        }

        public Appointment? GetLastAppointment()
        {
            if (Appointments.Count == 0)
                return null;

            return Appointments[Appointments.Count - 1];
        }

        public List<Appointment> FilterByMedic(Medic medic)
        {
            return Appointments.FindAll(c => c.Medic.Id == medic.Id);
        }

        public List<Appointment> GetPending()
        {
            return Appointments.FindAll(a => a.Status == AppointmentStatus.Pending);
        }

        public List<Appointment> GetAttended()
        {
            return Appointments.FindAll(a => a.Status == AppointmentStatus.Attended);
        }
    }
}