using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestoAttendanceAPI.Models
{
    public class EmployeeModel
    {
        public int EmployeeId { get; set; }
        public string DisplayName { get; set; }
        public string EmployeeName { get; set; }
        public string Role { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }
    }
}