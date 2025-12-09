using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Data
{
    public interface IDBContext : IDisposable
    {
        DbSet<T> SetEntity<T>() where T : class;

        Task<int> CommitChangesAsync();

    }
}
