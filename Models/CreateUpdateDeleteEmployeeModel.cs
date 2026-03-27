using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace RestoAttendanceAPI.Models
{
    public class CreateUpdateDeleteEmployeeModel
    {
        public string EmployeeName { get; set; }
        public string Role { get; set; }
        public string PhoneNumber { get; set; }
        public string Action { get; set; }
        public int? EmployeeId { get; set; }
    }
}
