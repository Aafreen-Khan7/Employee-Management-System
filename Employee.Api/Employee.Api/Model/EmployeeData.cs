using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.Api.Model
{
    [Table("employeeMaster")]
    public class  EmployeeData(string firstname)
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int emp_id { get; set; }
        [Required]

        [MaxLength(50)]
        public string firstname { get; set; } = firstname;
        [Required]
        [MaxLength(50)]
        public string lastname { get; set; }

        public string email { get; set; }
        [Required]
        [MaxLength(10)]
        [MinLength(10)]
        public string contactNo { get; set; }
        public string city { get; set; }
        public string address { get; set; }
       
    }
}
