using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MedicalScheduling
{
    public class Pacient : Person, INotifiable, IReportable
    {
        public string HealthInsurance { get; set; }
        public DateTime BirthDate { get; set; }
        [JsonIgnore]
        public MedicalRecord Record { get; set; }

public Pacient() : base(0, "", "", "")
    {
        HealthInsurance = "";
        BirthDate = default;
        Record = new MedicalRecord();
    }
        public Pacient(int id, string name, string email, string phoneNumber, string healthInsurance, DateTime birthDate)  : base(id, name, email, phoneNumber)
        {
            HealthInsurance = healthInsurance;
            BirthDate = birthDate;
            
            Record = new MedicalRecord();
        }

        public string GenerateReport()
        {
            return $"Pacient: {Name}, Health Insurance: {HealthInsurance}";
        }

        public void Notify(string message)
        {
            Console.WriteLine($"Notificación para {Name}: {message}");
        }
    }
}