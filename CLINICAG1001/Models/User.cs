using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace CLINICAG1001.Models
{
    public class User : IdentityUser
    {
        public string Role { get; set; }
        public DateTime Created_At { get; set; }

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
