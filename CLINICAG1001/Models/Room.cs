using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{
    public class Room
    {
        [Key]
        public int Room_Id { get; set; }
        public string Room_Name { get; set; } // اسم الغرفة
        public string Type { get; set; } // نوع الغرفة (كشف، انتظار...)
        public string Status { get; set; } // الحالة (مشغولة، فارغة...)

        public int Doctor_Id { get; set; }

        [ForeignKey("Doctor_Id")]
        public Doctor Doctor { get; set; }
    }
}
