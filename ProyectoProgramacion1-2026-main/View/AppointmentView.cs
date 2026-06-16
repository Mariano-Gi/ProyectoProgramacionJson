using MedicalScheduling.Controllers;

namespace MedicalScheduling.Views
{
    public class AppointmentView
    {
        private readonly AppointmentController _appointmentController;
        private readonly MedicController       _medicController;
        private readonly PacientController     _pacientController;

        public AppointmentView(
            AppointmentController appointmentController,
            MedicController       medicController,
            PacientController     pacientController)
        {
            _appointmentController = appointmentController;
            _medicController       = medicController;
            _pacientController     = pacientController;
        }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║          APPOINTMENTS MENU           ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("║  1. List all appointments            ║");
                Console.WriteLine("║  2. Create appointment               ║");
                Console.WriteLine("║  3. Confirm appointment              ║");
                Console.WriteLine("║  4. Cancel appointment               ║");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║  0. Back                             ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\nOption: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": ListAppointments();   break;
                    case "2": CreateAppointment();  break;
                    case "3": ConfirmAppointment(); break;
                    case "4": CancelAppointment();  break;
                    case "0": back = true;          break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Pause("Invalid option.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        private void ListAppointments()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ APPOINTMENT LIST ═══\n");
            Console.ResetColor();

            var appointments = _appointmentController.GetAllAppointments().ToList();
            if (!appointments.Any())
            {
                Pause("No appointments registered.");
                return;
            }

            Console.WriteLine($"  {"ID",-5} {"Date",-20} {"Patient",-22} {"Doctor",-22} {"Status",-12}");
            Console.WriteLine(new string('─', 84));
            foreach (var a in appointments)
                Console.WriteLine($"  {a.Id,-5} {a.Date:dd/MM/yyyy HH:mm,-20} {a.Pacient.Name,-22} {"Dr. " + a.Medic.Name,-22} {a.Status,-12}");

            Pause();
        }

        private void CreateAppointment()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ NEW APPOINTMENT ═══\n");
            Console.ResetColor();

            var doctors = _medicController.GetAllMedics().ToList();
            if (!doctors.Any()) { 
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("No doctors registered. Add a doctor first."); 
                Console.ResetColor();
                return; 
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Available doctors:");
            Console.ResetColor();
            foreach (var m in doctors)
                Console.WriteLine($"  [{m.Id}] Dr. {m.Name} – {m.Speciality}");

            var patients = _pacientController.GetAllPacients().ToList();
            if (!patients.Any()) { 
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("No patients registered. Add a patient first."); 
                Console.ResetColor();
                return; 
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nAvailable patients:");
            Console.ResetColor();
            foreach (var p in patients)
                Console.WriteLine($"  [{p.Id}] {p.Name}");

            int medicId   = ReadInt("\nDoctor ID");
            var medic = _medicController.GetMedicById(medicId);
            if (medic == null) { 
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("Doctor not found."); 
                Console.ResetColor();
                return; 
            }

            int patientId = ReadInt("Patient ID");
            var patient = _pacientController.GetPacientById(patientId);
            if (patient == null) { 
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("Patient not found."); 
                Console.ResetColor();
                return; 
            }
            // Mostrar horarios disponibles del médico y permitir elegir por índice
            var slots = medic.GetFreeSlots();
            if (slots.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("This doctor has no available slots.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n=== AVAILABLE SLOTS FOR Dr. {medic.Name} ===");
            Console.ResetColor();
            for (int i = 0; i < slots.Count; i++)
                Console.WriteLine($"  [{i + 1}] {slots[i]:dd/MM/yyyy HH:mm}");

            int slotIdx = ReadInt("Choose a slot (number)");
            if (slotIdx < 1 || slotIdx > slots.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("Invalid slot selection.");
                Console.ResetColor();
                return;
            }

            DateTime date = slots[slotIdx - 1];

            int newId = (_appointmentController.GetAllAppointments().Any()
                ? _appointmentController.GetAllAppointments().Max(a => a.Id)
                : 0) + 1;

            var appointment = _appointmentController.CreateAppointment(newId, date, patientId, medicId);

            if (appointment != null) {
                Console.ForegroundColor = ConsoleColor.Green;
                Pause($"✔ Appointment created with ID {appointment.Id}. Status: {appointment.Status}");
                Console.ResetColor();
            }
            else {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("✘ Could not create appointment. Doctor may not be available at that time.");
                Console.ResetColor();
            }
        }

        private void ConfirmAppointment()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ CONFIRM APPOINTMENT ═══\n");
            Console.ResetColor();

            int id = ReadInt("Appointment ID");
            bool ok = _appointmentController.ConfirmAppointment(id);
            if (ok) {
                Console.ForegroundColor = ConsoleColor.Green;
                Pause("✔ Appointment confirmed.");
                Console.ResetColor();
            } else {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("✘ Appointment not found.");
                Console.ResetColor();
            }
        }

        private void CancelAppointment()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ CANCEL APPOINTMENT ═══\n");
            Console.ResetColor();

            int id = ReadInt("Appointment ID");
            bool ok = _appointmentController.CancelAppointment(id);
            if (ok) {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("✔ Appointment cancelled.");
                Console.ResetColor();
            } else {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("✘ Appointment not found.");
                Console.ResetColor();
            }
        }

        // ── Helpers ──────────────────────────────────────────────
        private static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string val = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(val)) return val;
                Console.WriteLine("  ⚠ This field cannot be empty.");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                if (int.TryParse(Console.ReadLine(), out int val) && val > 0) return val;
                Console.WriteLine("  ⚠ Please enter a valid positive number.");
            }
        }

        private static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                    return dt;
                Console.WriteLine("  ⚠ Invalid format. Use dd/MM/yyyy HH:mm.");
            }
        }

        private static DateTime ReadFutureDateTime(string prompt)
        {
            while (true)
            {
                var dateTime = ReadDateTime(prompt);
                if (dateTime > DateTime.Now)
                    return dateTime;
                Console.WriteLine("  ⚠ The appointment must be scheduled in the future.");
            }
        }

        private static void Pause(string message = "")
        {
            if (!string.IsNullOrEmpty(message)) Console.WriteLine($"\n{message}");
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
