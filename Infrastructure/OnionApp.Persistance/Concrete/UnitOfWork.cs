using OnionApp.Application.Contracts;
using OnionApp.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Persistance.Concrete
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public async Task<bool> SaveChangesAsync()
        {
            return await context.SaveChangesAsync() > 0;
        }
    }
}
