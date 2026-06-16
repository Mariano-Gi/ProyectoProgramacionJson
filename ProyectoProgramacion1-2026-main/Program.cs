using System;
using System.Collections.Generic;
using MedicalScheduling;
using MedicalScheduling.Controllers;
using MedicalScheduling.Views;
Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
var repoPacient = new JsonRepository<Pacient>("pacients.json");
var repoMedic   = new JsonRepository<Medic>("medics.json");
var repoAppointment = new JsonRepository<Appointment>("appointments.json");

var pacientController     = new PacientController(repoPacient);
var medicController       = new MedicController(repoMedic);
var appointmentController = new AppointmentController(repoAppointment, medicController, pacientController);

var appointmentView = new AppointmentView(appointmentController, medicController, pacientController);
var medicView       = new MedicView(medicController);
var pacientView     = new PacientView(pacientController);

/// ─── SAMPLE DATA (solo si no hay datos persistidos) ───
if (!medicController.GetAllMedics().Any())
{
    var cardiology = medicController.AddSpecialty("Cardiology", "Heart and vascular medicine");
    var pediatrics = medicController.AddSpecialty("Pediatrics", "Child health");
    var general    = medicController.AddSpecialty("General Practice", "General medicine");

    var medic1 = medicController.Register("Carlos García",   "cgarcia@hospital.com",   "2236001001", new Office(101, 1), new List<int> { cardiology.Id });
    var medic2 = medicController.Register("Laura Martínez",  "lmartinez@hospital.com", "2236001002", new Office(102, 1), new List<int> { pediatrics.Id });
    var medic3 = medicController.Register("Roberto Sánchez", "rsanchez@hospital.com",  "2236001003", new Office(103, 1), new List<int> { general.Id });

    medicController.AddSlot(medic1.Id, new DateTime(2026, 6, 20, 9, 0, 0));
    medicController.AddSlot(medic1.Id, new DateTime(2026, 6, 20, 10, 0, 0));
    medicController.AddSlot(medic2.Id, new DateTime(2026, 6, 21, 11, 0, 0));
    medicController.AddSlot(medic3.Id, new DateTime(2026, 6, 22, 14, 0, 0));
}
if (!pacientController.GetAllPacients().Any())
{
    pacientController.Register("Ana Rodríguez", "ana@mail.com",  "2236002001", "OSDE",          new DateTime(1990, 5, 12));
    pacientController.Register("Juan Pérez",    "juan@mail.com", "2236002002", "Swiss Medical", new DateTime(1985, 3, 20));
}

// ─── MENÚ ──────────────────────────────────────────────
while (true)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════╗");
    Console.WriteLine("║      SISTEMA DE TURNOS       ║");
    Console.WriteLine("╠══════════════════════════════╣");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("║  1. Turnos                   ║");
    Console.WriteLine("║  2. Médicos                  ║");
    Console.WriteLine("║  3. Pacientes                ║");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("║  0. Salir                    ║");
    Console.WriteLine("╚══════════════════════════════╝");
    Console.ResetColor();
    Console.Write("\nElegí una opción: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": appointmentView.Show(); break;
        case "2": medicView.Show();       break;
        case "3": pacientView.Show();     break;
        case "0": return;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Opción inválida. Presioná Enter para continuar...");
            Console.ResetColor();
            Console.ReadLine();
            break;
    }
}