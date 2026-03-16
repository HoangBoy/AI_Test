using Microsoft.EntityFrameworkCore;
using {{Namespace}}.Domain.Entities;
using {{Namespace}}.Domain.Interfaces;
using {{Namespace}}.Infrastructure.Data;

namespace {{Namespace}}.Infrastructure.Repositories;

/// <summary>
/// Repository cho {{EntityName}} entity
/// </summary>
public class {{EntityName}}Repository : I{{EntityName}}Repository
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<{{EntityName}}> _dbSet;

    public {{EntityName}}Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<{{EntityName}}>();
    }

    /// <inheritdoc/>
    public async Task<{{EntityName}}?> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<(List<{{EntityName}}> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking().Where(e => !e.IsDeleted);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    /// <inheritdoc/>
    public async Task<List<{{EntityName}}>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(
        {{EntityName}} entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    /// <inheritdoc/>
    public void Update({{EntityName}} entity)
    {
        _dbSet.Update(entity);
    }

    /// <inheritdoc/>
    public void Delete({{EntityName}} entity)
    {
        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
    }
}
