using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Specialty
    {
        [Key]
        public int Specialty_Id { get; set; }
        public string Specialty_Name { get; set; } // اسم التخصص
        public string Description { get; set; } // وصف التخصص

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
