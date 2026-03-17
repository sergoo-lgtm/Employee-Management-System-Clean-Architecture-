using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.Domain.Entities
{
    [Table("employeetbl")]
    public class Employee
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int employeeid { get; set; }

        [Required, MaxLength(50)]
        public string name { get; set; } = string.Empty;

        [Required, StringLength(15, MinimumLength = 10)]
        public string contactNum { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;
        public string city { get; set; } = string.Empty;
        public string state { get; set; } = string.Empty;
        public string pincode { get; set; } = string.Empty;
        public string altContactNum { get; set; } = string.Empty;

        public int designationtid { get; set; }

        // التواريخ يفضل تكون كدة:
        public DateTime createdDate { get; set; } = DateTime.Now;
        public DateTime? modifiedDate { get; set; } 
    }
}