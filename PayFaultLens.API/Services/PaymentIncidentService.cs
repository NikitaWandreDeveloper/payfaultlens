using PayFaultLens.API.Interfaces;
using PayFaultLens.API.Models;

namespace PayFaultLens.API.Services;

public class PaymentIncidentService : IPaymentIncidentService
{
    public Task<IReadOnlyList<PaymentIncident>> GetIncidentsAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<PaymentIncident> incidents =
        [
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
                RecommendedAction =
                    "Verify payment status before retrying."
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
                RecommendedAction =
                    "Request an alternative payment method."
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
                RecommendedAction =
                    "Retrieve the original transaction result."
            }
        ];

        return Task.FromResult(incidents);
    }
}