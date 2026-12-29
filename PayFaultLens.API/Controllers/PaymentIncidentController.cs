using Microsoft.AspNetCore.Mvc;
using PayFaultLens.API.Interfaces;
using PayFaultLens.API.Models;

namespace PayFaultLens.API.Controllers;

[ApiController]
[Route("api/payment-incidents")]
public class PaymentIncidentController : ControllerBase
{
    private readonly IPaymentIncidentService _incidentService;

    public PaymentIncidentController(
        IPaymentIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PaymentIncident>>>
        GetIncidents(CancellationToken cancellationToken)
    {
        var incidents = await _incidentService
            .GetIncidentsAsync(cancellationToken);

        return Ok(incidents);
    }
}