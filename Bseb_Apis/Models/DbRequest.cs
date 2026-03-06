namespace Bseb_Apis.Models
{
    public class DbRequest
    {
        public string StoredProcedureName { get; set; }
        public List<KeyValuePair<string, object>> Parameters { get; set; } = new List<KeyValuePair<string, object>>();
    }
}
