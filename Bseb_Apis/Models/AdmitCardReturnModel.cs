namespace Bseb_Apis.Models
{
    public class AdmitCardReturnModel
    {
        public StudentBasicDetails? StudentDetails { get; set; }
        public List<SubjectDetails>? SubjectDetails { get; set; }
    }
    public class StudentBasicDetails
    {
        public string? StudentName { get; set; }
        public string? FatherName { get; set; } 
        public string? MotherName { get; set; } 
        public string? DateOfBirth { get; set; }
        public string? ExamType { get; set; }
        public string?casteCategory { get; set; }
        public string? Religion { get; set; }
        public string? faculty { get; set; }
        public string? StudentUniqueId { get; set; }
        
        public string? Aadhar { get; set; }
        public string?  MaritalStatus { get; set; }
        public string? VocationalAdditionalCollege { get; set; }
        public string? Gender { get; set; }
        public string? SchoolName { get; set; }
        public string? Rollcode { get; set; } 
        public string? RollNumber { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? ExamCenterName { get; set; }
        public string? ExamCenterCode { get; set; }
        public string? StudentPhotoPath { get; set; }
        public string? StudentSignaturePath { get; set; }
    }

    public class SubjectDetails
    {
        public string? SubjectName { get; set; }
        public string? SubjectCode { get; set; }
        public string? SubjectGroup { get; set; }
        public string? ExamDate { get; set; }
        public string? ExamTime { get; set; }
        public string? ExamShift { get; set; }
    }
}
