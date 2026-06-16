using System.Collections.Generic;
using System.Linq;

namespace MedicalScheduling.Controllers
{
    public class MedicController
    {
        private readonly IRepository<Medic> _repo;
        private List<Medic> _lista;
        private List<Specialty> _specialties;

        public MedicController(IRepository<Medic> repo)
        {
            _repo = repo;
            _lista = _repo.LeerTodos();
            _specialties = new List<Specialty>();
        }

        public IEnumerable<Medic> GetAllMedics() => _lista;

        public Medic? GetMedicById(int id) =>
            _lista.FirstOrDefault(m => m.Id == id);

        public Medic Register(string name, string email, string phoneNumber, Office office, List<int> specialtyIds)
        {
            int nextId = _lista.Any() ? _lista.Max(m => m.Id) + 1 : 1;
            var specialties = _specialties.Where(s => specialtyIds.Contains(s.Id)).ToList();
            var medic = new Medic(nextId, name, email, phoneNumber, specialties.FirstOrDefault()?.Name ?? "General")
            {
                Office = office,
                Specialties = specialties
            };
            _lista.Add(medic);
            _repo.GuardarTodos(_lista);
            return medic;
        }

        public Medic RegisterSpecialty(string name, string email, string phoneNumber, Office office, string subSpecialtyName, List<int> specialtyIds)
        {
            var specialties = _specialties.Where(s => specialtyIds.Contains(s.Id)).ToList();
            if (!string.IsNullOrWhiteSpace(subSpecialtyName))
            {
                var sub = AddSpecialty(subSpecialtyName, "Subespecialidad");
                specialties.Add(sub);
            }

            int nextId = _lista.Any() ? _lista.Max(m => m.Id) + 1 : 1;
            var medic = new Medic(nextId, name, email, phoneNumber, specialties.FirstOrDefault()?.Name ?? "Specialist")
            {
                Office = office,
                Specialties = specialties
            };
            _lista.Add(medic);
            _repo.GuardarTodos(_lista);
            return medic;
        }

        public Specialty AddSpecialty(string name, string description)
        {
            int nextId = _specialties.Any() ? _specialties.Max(s => s.Id) + 1 : 1;
            var specialty = new Specialty(nextId, name, description);
            _specialties.Add(specialty);
            return specialty;
        }

        public List<Specialty> GetAllSpecialties() => _specialties;

        public Specialty? GetSpecialtyById(int id) =>
            _specialties.FirstOrDefault(s => s.Id == id);

        public List<Medic> GetBySpecialty(int specialtyId) =>
            _lista.Where(m => m.Specialties.Any(s => s.Id == specialtyId)).ToList();

        public void AddMedic(Medic medic)
        {
            _lista.Add(medic);
            _repo.GuardarTodos(_lista);
        }

        public bool AddSlot(int medicId, DateTime slot)
        {
            var medic = GetMedicById(medicId);
            if (medic == null) return false;
            var result = medic.AddSlot(slot);
            if (result) _repo.GuardarTodos(_lista);
            return result;
        }

        public bool IsAvailable(int medicId, DateTime date)
        {
            var medic = GetMedicById(medicId);
            return medic != null && medic.IsAvailable(date);
        }

        public string? GetReport(int medicId) =>
            GetMedicById(medicId)?.GenerateReport();
    }
}