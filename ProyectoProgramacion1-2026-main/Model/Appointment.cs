namespace MedicalScheduling
{
    using System;
    using System.Text.Json.Serialization;

    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public AppointmentStatus Status { get; set; }

        // Solo se persisten los IDs
        public int MedicId { get; set; }
        public int PacientId { get; set; }

        // Las referencias completas NO se serializan
        [JsonIgnore]
        public Pacient Pacient { get; set; } = null!;
        [JsonIgnore]
        public Medic Medic { get; set; } = null!;

        public Appointment() { }

        public Appointment(int id, DateTime date, Pacient pacient, Medic medic)
        {
            Id = id;
            Date = date;
            Pacient = pacient;
            Medic = medic;
            PacientId = pacient.Id;
            MedicId = medic.Id;
            Status = AppointmentStatus.Pending;
        }
    }
}