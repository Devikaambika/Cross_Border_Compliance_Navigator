namespace ComplianceNavigator.Api.Models
{
    public class BusinessAction
    {
        public int Id { get; set; }
        public string ActionType { get; set; }
        public string Country { get; set; } 
        public string Description { get; set; } 


        public bool IsChecked { get; set; } 
        public bool IsCompliant { get; set; }
        public string ActionName { get; set; }
    }
}
