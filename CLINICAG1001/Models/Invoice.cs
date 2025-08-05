using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Invoice
    {
        [Key]
        public int Invoice_Id { get; set; }
        public int Patient_Id { get; set; }

        public decimal Amount_Due { get; set; } // المبلغ المطلوب
        public decimal Amount_Paid { get; set; } // المبلغ المدفوع
        public string Payment_Status { get; set; } // حالة الدفع

        [ForeignKey("Patient_Id")]
        public Patient Patient { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
