using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100)]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "Assigned ward is required")]
        [Display(Name = "Assigned Ward")]
        public string AssignedWard { get; set; } // General, ICU, Maternity, Pediatric

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;

        // Navigation property
        public virtual ICollection<Admission> Admissions { get; set; }
    }
}
