using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoteApp.Data
{
    public interface IDataHelper<Table> where Table : class
    {
        Task <List<Table>> GetAllAsync();

        Task<Table> GetAsync(int id);

        Task AddAsync(Table entity);

        Task UpdateAsync(int id ,Table entity);

        Task DeleteAsync(int id);
    }
}
