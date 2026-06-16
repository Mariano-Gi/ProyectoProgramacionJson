using System.Collections.Generic;

namespace MedicalScheduling
{
    public class MedicalContext
    {
        public List<Pacient> Pacients { get; } = new();
        public List<Medic> Medics { get; } = new();
        public List<Appointment> Appointments { get; } = new();
        public List<Specialty> Specialties { get; } = new();
    }
}
