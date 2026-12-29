using PayFaultLens.API.Models;

namespace PayFaultLens.API.Interfaces;

public interface IPaymentIncidentService
{
     Task<List<PaymentIncident>> GetIncidentsAsync(
        CancellationToken cancellationToken);
}