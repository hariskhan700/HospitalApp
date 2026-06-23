using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "CNIC is required")]
        [StringLength(15)]
        [Display(Name = "CNIC")]
        public string CNIC { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [StringLength(500)]
        [Display(Name = "Medical History")]
        public string MedicalHistory { get; set; }

        [Required(ErrorMessage = "Arrival type is required")]
        [Display(Name = "Arrival Type")]
        public string ArrivalType { get; set; } // Emergency or OPD

        // Navigation property
        public virtual ICollection<Admission> Admissions { get; set; }
    }
}
