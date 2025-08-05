using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Appointment
    {
        [Key]
        public int Appointment_Id { get; set; } // رقم الموعد

        public DateTime Appointment_Date { get; set; } // تاريخ ووقت الموعد
        public string Status { get; set; } // الحالة (محجوز، مكتمل، ملغي...)

        public int Patient_Id { get; set; }
        [ForeignKey("Patient_Id")]
        public Patient Patient { get; set; }
        [ForeignKey("Doctor_Id")]
        public int Doctor_Id { get; set; }
        public Doctor Doctor { get; set; }
        [ForeignKey("Clinic_Id")]
        public int Clinic_Id { get; set; }
        public Clinic Clinic { get; set; }
    }
}
