using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RestoAttendanceAPI.Models
{
    public class PunchOutModel
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        public DateTime? AttendanceDate { get; set; }
    }
}
