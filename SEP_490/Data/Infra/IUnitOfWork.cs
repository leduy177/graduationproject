using Data.Data;
using Model.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Infra
{
    public interface IUnitOfWork : IDisposable
    {
        SepV2Context Context { get; }
        //IUserRepository UserRepository { get; }
        
        //    IGenericRepository<Appointment> AppointmentRepository { get; }
        IBaseRepositoty<T> GenericRepository<T>() where T : class;

        int SaveChanges();
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}