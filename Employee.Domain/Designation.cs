using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.Domain.Entities
{
    [Table("designationtbl")]
    public class Designation
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int designationid { get; set; }

        [Required, MaxLength(50)]
        public string designationName { get; set; } = string.Empty;

        public int departmentid { get; set; }
    }
}