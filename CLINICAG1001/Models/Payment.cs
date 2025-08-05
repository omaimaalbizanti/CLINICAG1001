using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Payment
    {
        [Key]
        public int Payment_Id { get; set; }
        public int Invoice_Id { get; set; }

        public decimal Amount_Paid { get; set; }
        public DateTime Payment_Date { get; set; }
        public string Payment_Method { get; set; } // طريقة الدفع

        [ForeignKey("Invoice_Id")]
        public Invoice Invoice { get; set; }
    }
}
