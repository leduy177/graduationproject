using Data.Data;
using Data.Repositories;
using Model.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Infra
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SepV2Context _context;
        public UnitOfWork(SepV2Context dbContext)
        {
            _context = dbContext;
        }
        public SepV2Context Context => _context;

        public async Task BeginTransactionAsync()
        {
            await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _context.Database.CommitTransactionAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public IBaseRepositoty<T> GenericRepository<T>() where T : class
        {
            return new BaseRepository<T>(_context);
        }
        public async Task RollbackTransactionAsync()
        {
            await _context.Database.RollbackTransactionAsync();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
