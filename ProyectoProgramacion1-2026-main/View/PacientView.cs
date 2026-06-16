using MedicalScheduling.Controllers;

namespace MedicalScheduling.Views
{
    public class PacientView
    {
        private readonly PacientController _controller;

        public PacientView(PacientController controller)
        {
            _controller = controller;
        }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║            PATIENTS MENU             ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("║  1. List all patients                ║");
                Console.WriteLine("║  2. Add new patient                  ║");
                Console.WriteLine("║  3. View medical record              ║");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║  0. Back                             ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\nOption: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": ListPatients();    break;
                    case "2": AddPatient();      break;
                    case "3": ViewRecord();      break;
                    case "0": back = true;       break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Pause("Invalid option.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        private void ListPatients()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ PATIENT LIST ═══\n");
            Console.ResetColor();

            var patients = _controller.GetAllPacients().ToList();
            if (!patients.Any())
            {
                Pause("No patients registered.");
                return;
            }

            Console.WriteLine($"  {"ID",-5} {"Name",-25} {"Health Insurance",-20} {"Phone",-15}");
            Console.WriteLine(new string('─', 68));
            foreach (var p in patients)
                Console.WriteLine($"  {p.Id,-5} {p.Name,-25} {p.HealthInsurance,-20} {p.PhoneNumber,-15}");

            Pause();
        }

        private void AddPatient()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ NEW PATIENT ═══\n");
            Console.ResetColor();

            string name          = ReadString("Full name");
            string email         = ReadEmail("Email");
            string phone         = ReadPhone("Phone number");
            string healthIns     = ReadString("Health insurance");
            DateTime birthDate   = ReadDate("Birth date (dd/MM/yyyy)");

            int newId = (_controller.GetAllPacients().Any()
                ? _controller.GetAllPacients().Max(p => p.Id)
                : 0) + 1;

            var patient = new Pacient(newId, name, email, phone, healthIns, birthDate);
            _controller.AddPacient(patient);
            Console.ForegroundColor = ConsoleColor.Green;
            Pause($"✔ Patient '{name}' registered with ID {newId}.");
            Console.ResetColor();
        }

        private void ViewRecord()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ MEDICAL RECORD ═══\n");
            Console.ResetColor();

            int id = ReadInt("Patient ID");
            var record = _controller.GetMedicalRecord(id);

            if (record == null) { Console.ForegroundColor = ConsoleColor.Red; Pause("Patient not found."); Console.ResetColor(); return; }
            if (!record.Appointments.Any()) { Pause("No appointments in record."); return; }

            Console.WriteLine($"\n  {"ID",-5} {"Date",-20} {"Doctor",-25} {"Status",-12}");
            Console.WriteLine(new string('─', 65));
            foreach (var a in record.Appointments)
                Console.WriteLine($"  {a.Id,-5} {a.Date:dd/MM/yyyy HH:mm,-20} {("Dr. " + a.Medic.Name),-25} {a.Status,-12}");

            Pause();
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

        private static string ReadEmail(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                var value = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("  ⚠ Email cannot be empty.");
                    continue;
                }

                try
                {
                    var _ = new System.Net.Mail.MailAddress(value);
                    return value;
                }
                catch
                {
                    Console.WriteLine("  ⚠ Invalid email format.");
                }
            }
        }

        private static string ReadPhone(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                var value = Console.ReadLine()?.Trim() ?? string.Empty;
                var digits = new string(value.Where(char.IsDigit).ToArray());
                if (digits.Length >= 7 && digits.Length <= 15)
                    return value;
                Console.WriteLine("  ⚠ Please enter a valid phone number.");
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

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                    return dt;
                Console.WriteLine("  ⚠ Invalid format. Use dd/MM/yyyy.");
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
