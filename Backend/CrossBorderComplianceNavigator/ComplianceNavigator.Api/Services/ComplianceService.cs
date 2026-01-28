using ComplianceNavigator.Api.Agents;
using ComplianceNavigator.Api.Data;
using ComplianceNavigator.Api.Models;
using System.Linq;
using System.Collections.Generic; // List-kaga

namespace ComplianceNavigator.Api.Services
{
    public class ComplianceService
    {
        // 1. Unga Background service-la irukura athe 'ComplianceDbContext' pera use pannunga
        private readonly ComplianceDbContext _context;
        private readonly ComplianceAgent _agent;
        private readonly NotificationService _notification;

        // 2. Ella services-ayum inject pannunga
        public ComplianceService(
            ComplianceDbContext context,
            ComplianceAgent agent,
            NotificationService notification)
        {
            _context = context;
            _agent = agent;
            _notification = notification;
        }

        public ComplianceResult CheckCompliance(BusinessAction action)
        {
            // 3. Performance tip: Ovvoru thadavayum full table-ah fetch pannama iruka try pannunga
            var regulations = _context.Regulations.ToList();

            var result = _agent.Evaluate(action, regulations);

            if (!result.IsCompliant)
            {
                // ActionName-ah previous-ah fix pannathala, athai inga use pannalam
                _notification.SendAlert(
                    $"Violation in {action.Country}: {result.Reason} for Action: {action.ActionName}"
                );
            }

            return result;
        }
    }
}