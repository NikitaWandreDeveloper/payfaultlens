using Microsoft.EntityFrameworkCore;
using PayFaultLens.API.Models;

namespace PayFaultLens.API.Data
{
    public static class DemoDataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.PaymentIncidents.AnyAsync())
            {
                return;
            }

            var incidents = new List<PaymentIncident>
            {
                new PaymentIncident
                {
                    TransactionId = "TXN1001",
                    Amount = 5000.00m,
                    Currency = "INR",
                    PaymentGateway = "DemoGateway",
                    Status = "Unknown",
                    ErrorCode = "GATEWAY_TIMEOUT",
                    ErrorMessage = "Gateway response timed out.",
                    Severity = "High",
                    RecommendedAction = "Verify payment status before retrying."
                },
                new PaymentIncident
                {
                    TransactionId = "TXN1002",
                    Amount = 12500.00m,
                    Currency = "INR",
                    PaymentGateway = "DemoGateway",
                    Status = "Declined",
                    ErrorCode = "INSUFFICIENT_FUNDS",
                    ErrorMessage = "Insufficient account balance.",
                    Severity = "Medium",
                    RecommendedAction = "Request an alternative payment method."
                },
                new PaymentIncident
                {
                    TransactionId = "TXN1003",
                    Amount = 25000.00m,
                    Currency = "INR",
                    PaymentGateway = "DemoGateway",
                    Status = "Blocked",
                    ErrorCode = "DUPLICATE_REQUEST",
                    ErrorMessage = "Duplicate payment request detected.",
                    Severity = "High",
                    RecommendedAction = "Retrieve the original transaction result."
                }
            };

            await context.PaymentIncidents.AddRangeAsync(incidents);
            await context.SaveChangesAsync();
        }
    }
}