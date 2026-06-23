using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalApp.Models
{
    public class Admission
    {
        public int AdmissionId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor Doctor { get; set; }

        [Required(ErrorMessage = "Ward is required")]
        public string Ward { get; set; } // General, ICU, Maternity, Pediatric

        [Required(ErrorMessage = "Bed number is required")]
        [Range(1, 100)]
        [Display(Name = "Bed Number")]
        public int BedNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Admission Date")]
        public DateTime AdmissionDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Discharge Date")]
        public DateTime? DischargeDate { get; set; }

        // Active or Discharged
        public string Status { get; set; } = "Active";

        [StringLength(500)]
        [Display(Name = "Treatment Notes")]
        public string TreatmentNotes { get; set; }
    }
}
