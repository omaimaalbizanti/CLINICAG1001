using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Patient
    {
        [Key]
        public int Patient_Id { get; set; } // رقم تعريف المريض
        public string Patient_Name { get; set; } // اسم المريض
        public string Gender { get; set; } // الجنس
        public DateTime Birth_Date { get; set; } // تاريخ الميلاد
        public string Phone_Number { get; set; } // رقم الهاتف
        public string Address { get; set; } // العنوان
        public DateTime Created_At { get; set; } // تاريخ الإضافة

        // علاقات مع كيانات أخرى
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<MedicalReport> MedicalReports { get; set; } = new List<MedicalReport>();
    }
}
