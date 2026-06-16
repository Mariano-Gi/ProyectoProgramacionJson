using System.Collections.Generic;
using System.Linq;

namespace MedicalScheduling.Controllers
{
    public class PacientController
    {
        private readonly IRepository<Pacient> _repo;
        private List<Pacient> _lista;

        public PacientController(IRepository<Pacient> repo)
        {
            _repo = repo;
            _lista = _repo.LeerTodos();
        }

        public IEnumerable<Pacient> GetAllPacients() => _lista;

        public Pacient? GetPacientById(int id) =>
            _lista.FirstOrDefault(p => p.Id == id);

        public Pacient Register(string name, string email, string phoneNumber, string healthInsurance, DateTime birthDate)
        {
            int nextId = _lista.Any() ? _lista.Max(p => p.Id) + 1 : 1;
            var pacient = new Pacient(nextId, name, email, phoneNumber, healthInsurance, birthDate);
            _lista.Add(pacient);
            _repo.GuardarTodos(_lista);
            return pacient;
        }

        public void AddPacient(Pacient pacient)
        {
            _lista.Add(pacient);
            _repo.GuardarTodos(_lista);
        }

        public MedicalRecord? GetMedicalRecord(int pacientId) =>
            GetPacientById(pacientId)?.Record;

        public string? GetReport(int pacientId) =>
            GetPacientById(pacientId)?.GenerateReport();
    }
}