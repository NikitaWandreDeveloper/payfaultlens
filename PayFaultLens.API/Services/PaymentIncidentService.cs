using Microsoft.EntityFrameworkCore;
using PayFaultLens.API.Data;
using PayFaultLens.API.Interfaces;
using PayFaultLens.API.Models;

namespace PayFaultLens.API.Services;

public class PaymentIncidentService : IPaymentIncidentService
{
    private readonly AppDbContext _context;

    public PaymentIncidentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PaymentIncident>> GetIncidentsAsync(
        CancellationToken cancellationToken)
    {
        return await _context.PaymentIncidents
            .AsNoTracking()
            .OrderBy(x => x.TransactionId)
            .ToListAsync(cancellationToken);
    }
}