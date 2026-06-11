using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using HotelStaffService.Application.Interfaces;
using HotelStaffService.Infrastructure.Data;

namespace HotelStaffService.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly ConcurrentDictionary<Type, object> _repos = new();

        public UnitOfWork(AppDbContext context) { _context = context; }

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);
            if (!_repos.ContainsKey(type))
            {
                var repo = Activator.CreateInstance(typeof(HotelStaffService.Infrastructure.Repositories.Repository<>).MakeGenericType(type), _context);
                _repos.TryAdd(type, repo);
            }
            return (IRepository<T>)_repos[type];
        }

        public async Task<int> CommitAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}