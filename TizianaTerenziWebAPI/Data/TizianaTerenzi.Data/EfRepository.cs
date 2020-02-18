namespace TizianaTerenzi.Data
{
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;

    public class EfRepository<TEntity> : IRepository<TEntity>, IDisposable
        where TEntity : class
    {
        private readonly TizianaTerenziDbContext _context;

        private readonly DbSet<TEntity> _dbSet;

        public EfRepository(TizianaTerenziDbContext context)
        {
            this._context = context;
            this._dbSet = context.Set<TEntity>();
        }

        public IQueryable<TEntity> All()
        {
            return this._dbSet;
        }

        public async Task AddAsync(TEntity entity)
        {
            await this._dbSet.AddAsync(entity);
        }

        public Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            return this._dbSet.AddRangeAsync(entities);
        }

        public void Update(TEntity entity)
        {
            this._dbSet.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            this._dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            this._dbSet.RemoveRange(entities);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await this._context.SaveChangesAsync();
        }

        public void Dispose()
        {
            this._context.Dispose();
        }
    }
}