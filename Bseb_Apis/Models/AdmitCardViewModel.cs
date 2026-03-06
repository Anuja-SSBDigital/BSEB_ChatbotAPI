namespace Bseb_Apis.Models
{
    public class AdmitCardViewModel
    {
        public StudentBasicDetails Student { get; set; } = new();
        public List<SubjectDetails> Subjects { get; set; } = new();
        public string BaseUrl { get; set; }
    }
}
