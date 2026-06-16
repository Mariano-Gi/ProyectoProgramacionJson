using System.Collections.Generic;
using System.Linq;

namespace MedicalScheduling.Controllers
{
    public class AppointmentController
    {
        private readonly IRepository<Appointment> _repo;
        private List<Appointment> _lista;
        private readonly MedicController _medicController;
        private readonly PacientController _pacientController;

        public AppointmentController(IRepository<Appointment> repo, MedicController medicController, PacientController pacientController)
        {
            _repo = repo;
            _medicController = medicController;
            _pacientController = pacientController;
            _lista = _repo.LeerTodos();
            foreach (var a in _lista)
            {
                // Reconstituir referencias usando los IDs persistidos
                a.Medic   = _medicController.GetMedicById(a.MedicId)!;
                a.Pacient = _pacientController.GetPacientById(a.PacientId)!;
                a.Medic.Appointments.Add(a);
                a.Pacient.Record.Appointments.Add(a);
            }
        }

        private void Guardar() => _repo.GuardarTodos(_lista);

        public IEnumerable<Appointment> GetAllAppointments() => _lista;

        public Appointment? GetAppointmentById(int id) =>
            _lista.FirstOrDefault(a => a.Id == id);

        public Appointment? CreateAppointment(int id, DateTime date, int pacientId, int medicId)
        {
            var pacient = _pacientController.GetPacientById(pacientId);
            var medic   = _medicController.GetMedicById(medicId);

            if (date <= DateTime.Now || pacient == null || medic == null || !medic.IsAvailable(date))
                return null;

            var appointment = new Appointment(id, date, pacient, medic);
            _lista.Add(appointment);
            medic.Appointments.Add(appointment);
            pacient.Record.Appointments.Add(appointment);
            Guardar();
            return appointment;
        }

        public bool ConfirmAppointment(int appointmentId)
        {
            var a = GetAppointmentById(appointmentId);
            if (a == null) return false;
            a.Status = AppointmentStatus.Confirmed;
            Guardar();
            return true;
        }

        public bool ChangeStatus(int appointmentId, AppointmentStatus status)
        {
            var a = GetAppointmentById(appointmentId);
            if (a == null) return false;
            a.Status = status;
            Guardar();
            return true;
        }

        public bool CancelAppointment(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Cancelled);
    }
}