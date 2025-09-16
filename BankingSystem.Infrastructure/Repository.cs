using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BankingSystem.Infrastructure;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly BankingDbContext _ctx;
    private readonly DbSet<T> _set;

    public Repository(BankingDbContext ctx)
    {
        _ctx = ctx;
        _set = _ctx.Set<T>();
    }

    public async Task<T?> GetAsync(Guid id) => await _set.FindAsync(id);

    public IQueryable<T> Query() => _set.AsQueryable();

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);
}
