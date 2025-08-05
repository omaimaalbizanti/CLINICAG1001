using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class MedicalReport
    {
        [Key]
        public int Report_Id { get; set; }
        public int Patient_Id { get; set; }
        public int Doctor_Id { get; set; }
        public int Clinic_Id { get; set; }

        public string Diagnosis { get; set; }
        public string Lab_Results { get; set; }
        public string Notes { get; set; }

        [ForeignKey("Patient_Id")]
        public Patient Patient { get; set; }
        [ForeignKey("Doctor_Id")]
        public Doctor Doctor { get; set; }
        [ForeignKey("Clinic_Id")]
        public Clinic Clinic { get; set; }
    }
}
