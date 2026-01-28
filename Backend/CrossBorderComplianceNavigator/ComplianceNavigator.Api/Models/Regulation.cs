namespace ComplianceNavigator.Api.Models
{
    public class Regulation
    {
        public int Id { get; set; }
        public string Country { get; set; }
        public string Rule{ get; set; }
        public bool IsRestricted { get; set; }
    }
}
