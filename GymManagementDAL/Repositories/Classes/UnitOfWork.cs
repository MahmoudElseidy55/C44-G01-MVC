using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly Dictionary<Type, object> _repositories = new();
        private readonly GYMDbContext dbContext;
        public UnitOfWork(GYMDbContext _dbContext , ISessionRepository sessionRepository)
        {
            dbContext = _dbContext;
            SessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository  { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var EntityType = typeof(TEntity);
            if (_repositories.TryGetValue(EntityType, out var Repo))
                return (IGenericRepository<TEntity>) Repo;
            
            var NewRepo = new GenericRepository<TEntity>(dbContext);
            _repositories[EntityType] = NewRepo;
            return NewRepo;

        }

        public int SaveChanges()
        {
           return dbContext.SaveChanges();
        }
    }
}
