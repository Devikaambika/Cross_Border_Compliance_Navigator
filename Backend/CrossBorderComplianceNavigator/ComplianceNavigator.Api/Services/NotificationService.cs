namespace ComplianceNavigator.Api.Services;

public class NotificationService
{
    public void SendAlert(string message)
    {
        Console.WriteLine("📧 ALERT SENT: " + message);
    }
}
