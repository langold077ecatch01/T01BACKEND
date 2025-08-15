// src/T01Api.Infrastructure/Repositories/T01Repository.cs
using T01Api.Application.Repositories;
using T01Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace T01Api.Infrastructure.Repositories;

public class T01Repository : IT01Repository
{
    private readonly T01DbContext _context;

    public T01Repository(T01DbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(T01 entity)
    {
        await _context.T01s.AddAsync(entity);
        await _context.SaveChangesAsync();
    }
}

// DbContext
public class T01DbContext : DbContext
{
    public T01DbContext(DbContextOptions<T01DbContext> options) : base(options) { }

    public DbSet<T01> T01s => Set<T01>();
}
