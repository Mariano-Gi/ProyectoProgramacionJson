using System;
using System.Linq;

namespace MedicalScheduling
{
    public class SpecialtyMedic : Medic
    {
        public string SubSpecialty { get; set; }

        public SpecialtyMedic(int id, string name, string email, string phoneNumber, string speciality, string subSpecialty)
            : base(id, name, email, phoneNumber, speciality)
        {
            SubSpecialty = subSpecialty;
        }

        public override bool IsAvailable(DateTime date)
        {
            return base.IsAvailable(date);
        }
    }
}