using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMicroservice.DataAccess.Models
{
    public class UpdateEmployeePatchDTO
    {
        public string? EmpName { get; set; }
        public string? Department { get; set; }
        public decimal? Salary { get; set; }
        public bool? IsActive { get; set; }
    }
}
