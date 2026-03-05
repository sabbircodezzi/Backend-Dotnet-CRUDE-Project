using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUDE_Project.Model
{
    [Table("StudentMaster")]
    public class Student
    {
        public int StudentId { get; set; }
        [Required,MaxLength(50)]
        public string StudentName { get; set; } = string.Empty;
        [Required, MaxLength(11)]
        public string MobileNo { get; set; } = string.Empty;

        //[Required, MaxLength(20)]
        public string Email { get; set; } = string.Empty;
        public int DivisionId { get; set; } 
        public int DistrictId { get; set; }

        //[Required, MaxLength(8)]
        //public string Pincode { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
