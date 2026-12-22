namespace DbAccess.Repos;

using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces.Repos;
using DbAccess.Implementation;

public class UnitOfWork : IUnitOfWork
{
    private readonly DocflowDbContext _context;

    public UnitOfWork(DocflowDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
