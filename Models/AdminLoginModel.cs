using System.ComponentModel.DataAnnotations;

namespace RestoAttendanceAPI.Models
{
    public class AdminLoginModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
