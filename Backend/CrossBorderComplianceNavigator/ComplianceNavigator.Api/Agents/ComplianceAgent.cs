using ComplianceNavigator.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComplianceNavigator.Api.Agents
{
    public class ComplianceAgent
    {
        public ComplianceResult Evaluate(
            BusinessAction action,
            List<Regulation> regulations)
        {
            // 1️⃣ Filter rules by country
            var countryRules = regulations
                .Where(r => r.Country == action.Country)
                .ToList();

            // 2️⃣ No rules → allow action
            if (!countryRules.Any())
            {
                return new ComplianceResult
                {
                    IsCompliant = true,
                    Message = "No regulations found. Action allowed."
                };
            }

            // 3️⃣ Find violated rule (restricted + keyword match)
            var violatedRule = countryRules.FirstOrDefault(r =>
                r.IsRestricted &&
                !string.IsNullOrWhiteSpace(action.ActionType) &&
                !string.IsNullOrWhiteSpace(r.Rule) &&
                action.ActionType.Contains(r.Rule, StringComparison.OrdinalIgnoreCase)
            );

            // 4️⃣ If violation → block
            if (violatedRule != null)
            {
                return new ComplianceResult
                {
                    IsCompliant = false,
                    Message = "Compliance violation",
                    Rule = violatedRule.Rule
                };
            }

            // 5️⃣ Else compliant
            return new ComplianceResult
            {
                IsCompliant = true,
                Message = "Action complies with regulations."
            };
        }
    }
}
