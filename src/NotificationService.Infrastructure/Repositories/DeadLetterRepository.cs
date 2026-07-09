using NotificationService.Application.Abstractions;
using NotificationService.Domain.Entities;
using NotificationService.Infrastructure.Persistence;

namespace NotificationService.Infrastructure.Repositories;

public class DeadLetterRepository : IDeadLetterRepository
{
    private readonly NotificationDbContext _context;

    public DeadLetterRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DeadLetter deadLetter, CancellationToken cancellationToken)
    {
        await _context.DeadLetters.AddAsync(deadLetter, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
