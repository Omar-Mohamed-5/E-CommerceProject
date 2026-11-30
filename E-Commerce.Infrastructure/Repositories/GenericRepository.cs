using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class GenericRepository<TEntity,TKey>(StoreDBContext dBContext):IGenericRepository<TEntity,TKey>
        where TEntity:BaseEntity<TKey>
    {
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await dBContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(TKey Id, CancellationToken ct = default)
            => await dBContext.Set<TEntity>().FindAsync([Id!],ct).AsTask();

        public void Add(TEntity entity) => dBContext.Set<TEntity>().Add(entity);

        public void Updaye(TEntity entity) => dBContext.Set<TEntity>().Update(entity);

        public void Remove(TEntity entity) => dBContext.Set<TEntity>().Remove(entity);
    }
}
