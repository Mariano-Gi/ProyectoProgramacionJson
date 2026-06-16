using MedicalScheduling.Controllers;

namespace MedicalScheduling.Views
{
    public class MedicView
    {
        private readonly MedicController _controller;

        public MedicView(MedicController controller)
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
                Console.WriteLine("║             DOCTORS MENU             ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("║  1. List all doctors                 ║");
                Console.WriteLine("║  2. Add new doctor                   ║");
                Console.WriteLine("║  3. Check availability               ║");
                Console.WriteLine("║  4. View doctor report               ║");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║  0. Back                             ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\nOption: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": ListDoctors();        break;
                    case "2": AddDoctor();          break;
                    case "3": CheckAvailability();  break;
                    case "4": ViewReport();         break;
                    case "0": back = true;          break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Pause("Invalid option.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        private void ListDoctors()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ DOCTOR LIST ═══\n");
            Console.ResetColor();

            var doctors = _controller.GetAllMedics().ToList();
            if (!doctors.Any())
            {
                Pause("No doctors registered.");
                return;
            }

            Console.WriteLine($"  {"ID",-5} {"Name",-25} {"Specialty",-20} {"Phone",-15}");
            Console.WriteLine(new string('─', 68));
            foreach (var m in doctors)
                Console.WriteLine($"  {m.Id,-5} {"Dr. " + m.Name,-25} {m.Speciality,-20} {m.PhoneNumber,-15}");

            Pause();
        }

        private void AddDoctor()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ NEW DOCTOR ═══\n");
            Console.ResetColor();

            string name      = ReadString("Full name");
            string email     = ReadEmail("Email");
            string phone     = ReadPhone("Phone number");
            string specialty = ReadString("Specialty");

            int newId = (_controller.GetAllMedics().Any()
                ? _controller.GetAllMedics().Max(m => m.Id)
                : 0) + 1;

            var doctor = new Medic(newId, name, email, phone, specialty);
            _controller.AddMedic(doctor);
            Console.ForegroundColor = ConsoleColor.Green;
            Pause($"✔ Dr. '{name}' registered with ID {newId}.");
            Console.ResetColor();
        }

        private void CheckAvailability()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ DOCTOR SLOTS AND STATUS ═══\n");
            Console.ResetColor();

            int id = ReadInt("Doctor ID");
            var medic = _controller.GetMedicById(id);
            if (medic == null) { Console.ForegroundColor = ConsoleColor.Red; Pause("Doctor not found."); Console.ResetColor(); return; }

            // Unir slots ofrecidos y fechas de citas registradas
            var dates = medic.AvailableSlots
                .Union(medic.Appointments.Select(a => a.Date))
                .OrderBy(d => d)
                .ToList();

            if (!dates.Any()) { Pause("No slots or appointments for this doctor."); return; }

            Console.WriteLine($"  {"Fecha y Hora",-20} {"Estado",-12} {"Paciente",-25}");
            Console.WriteLine(new string('─', 64));

            foreach (var dt in dates)
            {
                var appt = medic.Appointments.FirstOrDefault(a => a.Date == dt);
                string estado;
                string paciente = "-";
                if (appt == null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    estado = dt > DateTime.Now ? "Disponible" : "Libre (pasada)";
                    Console.ResetColor();
                }
                else
                {
                    if (appt.Status == AppointmentStatus.Pending)
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    else if (appt.Status == AppointmentStatus.Confirmed)
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    else if (appt.Status == AppointmentStatus.Cancelled)
                        Console.ForegroundColor = ConsoleColor.Red;
                    else if (appt.Status == AppointmentStatus.Attended)
                        Console.ForegroundColor = ConsoleColor.Green;

                    estado = appt.Status.ToString();
                    paciente = appt.Pacient?.Name ?? "-";
                }

                Console.WriteLine($"  {dt:dd/MM/yyyy HH:mm,-20} {estado,-12} {paciente,-25}");
                Console.ResetColor();
            }

            Pause();
        }

        private void ViewReport()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══ DOCTOR REPORT ═══\n");
            Console.ResetColor();

            int id = ReadInt("Doctor ID");
            string? report = _controller.GetReport(id);
            if (report == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Pause("Doctor not found.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Pause(report);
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

        private static void Pause(string message = "")
        {
            if (!string.IsNullOrEmpty(message)) Console.WriteLine($"\n{message}");
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
