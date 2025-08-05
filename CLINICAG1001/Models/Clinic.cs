using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Clinic
    {
        [Key]
        public int Clinic_Id { get; set; }
        public string Clinic_Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } // حالة العيادة

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<MedicalReport> MedicalReports { get; set; } = new List<MedicalReport>();

    }
}
