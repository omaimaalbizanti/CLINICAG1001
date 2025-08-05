using Microsoft.CodeAnalysis;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Doctor
    {
        [Key]
        public int Doctor_Id { get; set; } // رقم تعريف الطبيب
        public string Doctor_Name { get; set; } // اسم الطبيب
        public int Specialty_Id { get; set; } // التخصص
        public string Phone_Number { get; set; } // رقم الهاتف
        public string Work_Days { get; set; } // أيام العمل
        public int Clinic_Id { get; set; } // العيادة

        [ForeignKey("Specialty_Id")]
        public Specialty Specialty { get; set; }

        [ForeignKey("Clinic_Id")]
        public Clinic Clinic { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
        public ICollection<MedicalReport> MedicalReports { get; set; } = new List<MedicalReport>();
    }
}
