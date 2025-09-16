using System;
using System.Linq;
using System.Threading.Tasks;

namespace BankingSystem.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetAsync(Guid id);
    IQueryable<T> Query();
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
