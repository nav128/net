using Microsoft.EntityFrameworkCore;
using NameListAPI.Models;

namespace NameListAPI.Data
{
    public interface INameRepository
    {
        Task<IEnumerable<Name>> GetAllAsync();
        Task<Name?> GetByIdAsync(int id);
        Task<Name> AddAsync(Name name);
        Task<Name?> UpdateAsync(int id, Name name);
        Task<bool> DeleteAsync(int id);
        Task<List<Name>> AddRangeAsync(List<Name> names);
    }

    public class NameRepository : INameRepository
    {
        private readonly NameListContext _context;

        public NameRepository(NameListContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Name>> GetAllAsync()
        {
            return await _context.Names.ToListAsync();
        }

        public async Task<Name?> GetByIdAsync(int id)
        {
            return await _context.Names.FindAsync(id);
        }

        public async Task<Name> AddAsync(Name name)
        {   
            _context.Names.Add(name);
            await _context.SaveChangesAsync();
            return name;
        }

        public async Task<List<Name>> AddRangeAsync(List<Name> names)
        {
            _context.Names.AddRange(names);
            await _context.SaveChangesAsync();
            return names;
        }

        public async Task<Name?> UpdateAsync(int id, Name name)
        {
            var existing = await _context.Names.FindAsync(id);
            if (existing == null)
                return null;

            existing.FirstName = name.FirstName;
            existing.LastName = name.LastName;
            existing.Email = name.Email;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var name = await _context.Names.FindAsync(id);
            if (name == null)
                return false;

            _context.Names.Remove(name);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
