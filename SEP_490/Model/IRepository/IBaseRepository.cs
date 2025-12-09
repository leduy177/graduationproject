using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Model.IRepository
{
    public interface IBaseRepositoty<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> expression = null,
            params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> expression = null);

        Task<IEnumerable<T>> GetAllWithIncludesAsync(
          Expression<Func<T, bool>> expression = null,
          List<string>? includes = null);
        Task<T> GetAsync(Expression<Func<T, bool>> expression);

        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync(Expression<Func<T, bool>> expression = null);

        Task<T?> GetByIdAsync(
    Expression<Func<T, bool>> expression,
    params Expression<Func<T, object>>[] includes);

        Task<IEnumerable<Club>> getByClubStyleIdAsync(int id);

       // Task<IEnumerable<Club>> getByMaterialIdAsync(int id);

        Task<T> CreateAsync(T TEntity);
        Task<IEnumerable<T>> CreateAsync(IEnumerable<T> entities);
        Task DeleteAsync(int id);
        Task DeleteAsync(Expression<Func<T, bool>> expression);
        Task<T> UpdateASync(T entity);
        Task<IEnumerable<T>> UpdateAsync(IEnumerable<T> entities);

        Task<int> CountAsync(Expression<Func<T, bool>> expression = null);

        Task<int> CountAsync(string include, Expression<Func<T, bool>> expression = null);

        Task<int> GetMaxAsync(Expression<Func<T, int>> selector, Expression<Func<T, bool>> expression = null);

    }
}
