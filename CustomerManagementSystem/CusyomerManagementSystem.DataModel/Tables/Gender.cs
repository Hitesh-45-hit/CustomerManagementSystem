using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.DataModel.Tables
{
    public class Gender
    {

        [Key]
        [MaxLength(1)]
        public short ID { get; set; }
        public string Name { get; set; }
    }
}
