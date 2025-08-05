using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Prescription
    {
        [Key]
        public int Prescription_Id { get; set; }
        public int Patient_Id { get; set; }
        public int Doctor_Id { get; set; }
        public DateTime Prescription_Date { get; set; }

        [ForeignKey("Patient_Id")]
        public Patient Patient { get; set; }
        [ForeignKey("Doctor_Id")]
        public Doctor Doctor { get; set; }

        public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
    }
}
