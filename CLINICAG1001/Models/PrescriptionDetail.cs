using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class PrescriptionDetail
    {
        [Key]
        public int Detail_Id { get; set; }
        public int Prescription_Id { get; set; }

        public string Medicine_Name { get; set; } // اسم الدواء
        public string Dosage { get; set; } // الجرعة
        public string Instructions { get; set; } // التعليمات

        [ForeignKey("Prescription_Id")]
        public Prescription Prescription { get; set; }
    }
}
