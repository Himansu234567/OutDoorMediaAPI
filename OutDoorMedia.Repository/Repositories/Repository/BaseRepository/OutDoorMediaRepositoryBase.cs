//using Dapper;
//using OutDoorMedia.Repository.Factory;
//using System.Data;

//namespace OutDoorMedia.Repository.Repositories.Repository.BaseRepository
//{
//    public abstract class BaseRepository
//    {
//        protected readonly IOutDoorMediaDBConnectionFactory _factory;

//        protected BaseRepository(IOutDoorMediaDBConnectionFactory factory)
//        {
//            _factory = factory;
//        }

//        protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
//        {
//            using IDbConnection db = _factory.CreateConnection();
//            return await db.QueryAsync<T>(sql, param);
//        }

//        protected async Task<int> ExecuteAsync(string sql, object param = null)
//        {
//            using IDbConnection db = _factory.CreateConnection();
//            return await db.ExecuteAsync(sql, param);
//        }
//    }
//}






using System;
using System.Data;
using OutDoorMedia.Repository.Factory;

namespace OutDoorMedia.Repository.BaseRepository
{
    public class OutDoorMediaRepositoryBase : IDisposable
    {
        protected IDbConnection Connection;
        private bool _disposed;

        protected OutDoorMediaRepositoryBase(
            IOutDoorMediaDBConnectionFactory connectionFactory)
        {
            try
            {
                Connection = connectionFactory.GetConnection;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    Connection?.Dispose();
                }
                _disposed = true;
            }
        }

        ~OutDoorMediaRepositoryBase()
        {
            Dispose(false);
        }
    }
}

