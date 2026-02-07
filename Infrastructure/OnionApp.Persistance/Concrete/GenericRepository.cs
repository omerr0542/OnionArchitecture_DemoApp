using Microsoft.EntityFrameworkCore;
using OnionApp.Application.Contracts;
using OnionApp.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Persistance.Concrete
{
    public class GenericRepository<TEntity>(AppDbContext context) 
        : IRepository<TEntity> where TEntity : class
    {
        public async Task AddAsync(TEntity entity)
        {
            await context.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            context.Remove(entity);
        }

        public async Task<IList<TEntity>> GetAllAsync()
        {
            return await context.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
            return await context.Set<TEntity>().FindAsync(id);
        }

        public void Update(TEntity entity)
        {
            context.Update(entity);
        }
    }
}
