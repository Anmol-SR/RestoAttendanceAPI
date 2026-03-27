using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RestoAttendanceAPI.Models
{
    public class PunchInModel
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        [Required]
        public IFormFile Photo { get; set; }
        public DateTime? PunchInTime { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? AttendanceDate { get; set; }
    }
}
