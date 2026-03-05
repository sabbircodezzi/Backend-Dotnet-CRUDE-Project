namespace CRUDE_Project.DTOs
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public int DivisionId { get; set; } 
        public string District { get; set; } = string.Empty;
        public int DistrictId { get; set; } 
        //public string Pincode { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
