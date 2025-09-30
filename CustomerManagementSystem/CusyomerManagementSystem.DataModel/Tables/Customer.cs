using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.DataModel.Tables
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        public string FisrtName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? MobileNumber { get; set; }

        [ForeignKey("GenderID")]
        public Gender? Gender { get; set; }
        public short? GenderID { get; set; }

        [ForeignKey("BranchId")]
        public int BranchId { get; set; }
        public virtual Branch? Branch { get; set; }

        [Range(0, 150)] // Assuming a reasonable range for age
        public int? Age { get; set; }
 
        // Full address of the individual
        [MaxLength(300)]
        public string? Address { get; set; }

        // Services provided during the event
        [MaxLength(300)]
        public string? ServiceGiven { get; set; }
        public DateTime? CreatedOn { get; set; }

    }
}
