using PayFaultLens.API.Models;

namespace PayFaultLens.API.Interfaces;

public interface IPaymentIncidentService
{
    Task<IReadOnlyList<PaymentIncident>> GetIncidentsAsync(
        CancellationToken cancellationToken = default);
}