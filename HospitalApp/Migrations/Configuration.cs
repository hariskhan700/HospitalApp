namespace HospitalApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using HospitalApp.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<HospitalApp.Models.HospitalContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(HospitalApp.Models.HospitalContext context)
        {
            // Seed Doctors
            context.Doctors.AddOrUpdate(d => d.FullName,
                new Doctor { FullName = "Dr. Ahmed Khan", Specialization = "General Medicine", AssignedWard = "General", Phone = "0300-1234567", IsAvailable = true },
                new Doctor { FullName = "Dr. Sara Ali", Specialization = "Intensive Care", AssignedWard = "ICU", Phone = "0301-2345678", IsAvailable = true },
                new Doctor { FullName = "Dr. Fatima Zahra", Specialization = "Gynecology", AssignedWard = "Maternity", Phone = "0302-3456789", IsAvailable = true },
                new Doctor { FullName = "Dr. Hassan Raza", Specialization = "Pediatrics", AssignedWard = "Pediatric", Phone = "0303-4567890", IsAvailable = true },
                new Doctor { FullName = "Dr. Bilal Hussain", Specialization = "Surgery", AssignedWard = "General", Phone = "0304-5678901", IsAvailable = false }
            );

            // Seed Patients
            context.Patients.AddOrUpdate(p => p.CNIC,
                new Patient { FullName = "Ali Raza", CNIC = "42101-1234567-1", Phone = "0311-1111111", DateOfBirth = new DateTime(1990, 5, 10), Gender = "Male", MedicalHistory = "Hypertension", ArrivalType = "OPD" },
                new Patient { FullName = "Ayesha Tariq", CNIC = "42101-2345678-2", Phone = "0312-2222222", DateOfBirth = new DateTime(1985, 8, 20), Gender = "Female", MedicalHistory = "Diabetes", ArrivalType = "Emergency" },
                new Patient { FullName = "Usman Shah", CNIC = "42101-3456789-3", Phone = "0313-3333333", DateOfBirth = new DateTime(2000, 3, 15), Gender = "Male", MedicalHistory = "None", ArrivalType = "OPD" }
            );

            context.SaveChanges();
        }
    }
}
