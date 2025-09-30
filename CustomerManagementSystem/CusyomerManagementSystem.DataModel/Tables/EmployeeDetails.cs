using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.DataModel.Tables
{
    public class EmployeeDetails
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string? OfficialEmail { get; set; }
        [Column(TypeName = "date")]
        public DateTime DOB { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DOJ { get; set; }

        [ForeignKey("BranchId")]
        public int BranchId { get; set; }
        public virtual Branch? Branch { get; set; }

        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public virtual User? User { get; set; }
        public string? PANNumber { get; set; }
        public string? AdharNumber { get; set; }
        public string? EmployeeId { get; set; }
        public string? Designation { get; set; }
        public string? Qualification { get; set; }

    }
}
