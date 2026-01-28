namespace ComplianceNavigator.Api.Models
{
    public class ComplianceResult
    {
        public bool IsCompliant { get; set; }
        public string Message { get; set; }
        public object Reason { get; set; }
        public object Rule { get; set; }
    }
}
