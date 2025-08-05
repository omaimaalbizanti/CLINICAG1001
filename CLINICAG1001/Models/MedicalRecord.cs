using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class MedicalRecord
    {
        [Key]
        public int Record_Id { get; set; }
        public int Patient_Id { get; set; }

        public DateTime Visit_Date { get; set; }
        public string Diagnosis { get; set; } // التشخيص
        public string Treatment { get; set; } // العلاج
        public string Notes { get; set; } // ملاحظات

        [ForeignKey("Patient_Id")]
        public Patient Patient { get; set; }
    }
}
