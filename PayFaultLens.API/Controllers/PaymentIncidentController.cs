using Microsoft.AspNetCore.Mvc;

namespace PayFaultLens.API.Controllers;

[ApiController]
[Route("api/payment-incidents")]
public class PaymentIncidentController : ControllerBase
{
    [HttpGet]
    public IActionResult GetIncidents()
    {
        var incident = new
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
        };

        return Ok(incident);
    }
}