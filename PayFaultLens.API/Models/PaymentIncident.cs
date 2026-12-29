namespace PayFaultLens.API.Models;

public class PaymentIncident
{
    public required string TransactionId { get; init; }
    public decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required string PaymentGateway { get; init; }
    public required string Status { get; init; }
    public required string ErrorCode { get; init; }
    public required string ErrorMessage { get; init; }
    public required string Severity { get; init; }
    public required string RecommendedAction { get; init; }
}