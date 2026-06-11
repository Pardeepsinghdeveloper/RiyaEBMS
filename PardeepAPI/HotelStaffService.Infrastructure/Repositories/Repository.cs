using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelStaffService.Application.Interfaces;
using HotelStaffService.Infrastructure.Data;

namespace HotelStaffService.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        public Repository(AppDbContext context) { _context = context; }

        public async Task AddAsync(T entity) => await _context.Set<T>().AddAsync(entity);
        public async Task<IEnumerable<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();
        public async Task<T> GetByIdAsync(Guid id) => await _context.Set<T>().FindAsync(id);
        public void Remove(T entity) => _context.Set<T>().Remove(entity);
        public void Update(T entity) => _context.Set<T>().Update(entity);
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            await Task.FromResult(_context.Set<T>().AsQueryable().Where(predicate).AsEnumerable());
    }
}