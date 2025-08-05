using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CLINICAG1001.Models
{

    public class Notification
    {
        [Key]
        public int Notification_Id { get; set; }

        public string User_Id { get; set; } // <-- كان int، صار string

        public string Message { get; set; }
        public DateTime Created_At { get; set; }
        public bool IsRead { get; set; }

        [ForeignKey("User_Id")]
        public User User { get; set; }
    }


}
