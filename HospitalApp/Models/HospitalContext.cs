using System.Data.Entity;

namespace HospitalApp.Models
{
    public class HospitalContext : DbContext
    {
        public HospitalContext() : base("name=HospitalContext")
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Admission> Admissions { get; set; }
    }
}
