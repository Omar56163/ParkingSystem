using Microsoft.EntityFrameworkCore;
using ParkingSystem.Application.Common.Interfaces;
using ParkingSystem.Infrastructure.Persistence.Repositories;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace ParkingSystem.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ParkingDbContext _context;
        private readonly ConcurrentDictionary<Type, object> _repositories = new();

        public UnitOfWork(ParkingDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity);
            if (_repositories.TryGetValue(type, out var repo))
            {
                return (IGenericRepository<TEntity>)repo;
            }

            var newRepo = new GenericRepository<TEntity>(_context);
            _repositories[type] = newRepo;
            return newRepo;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

        public ValueTask DisposeAsync()
        {
            return _context.DisposeAsync();
        }
    }
}


