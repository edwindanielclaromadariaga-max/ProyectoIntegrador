using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using WinFormsApp1.DinamicStructure;
using WinFormsApp1.Persistence;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Infraestructure
{
    internal class Repository<T, E> : IUnidOfWork, IRepository<T, E> where T : class, IFactorycs<T>, IEntity<E>, ISerialize<T>
    {
        private Lista<T> _cache;
        private DataStore<T> _store;

        public Repository(string path)
        {
            _store = new DataStore<T>(path);
            _cache = _store.loadAll().ToLista() ?? new Lista<T>();
        }

        public void Add(T entity)
        {
            _cache.Add(entity);
        }

        public void Commit()
        {
            _store.SaveAll(_cache);
        }

        public void Delete(E id)
        {
            _cache.Remove(GetById(id));
        }

        public bool Exist(E id)
        {
            return _cache.Exists(d => d.Id.Equals(id));
        }

        public IEnumerable<T> GetAll()
        {
            return _cache;
        }

        public T GetById(E id)
        {
            return _cache.FirstOrDefault(d => d.Id.Equals(id));
        }

        public void Update(T entity)
        {
            int index =  _cache.FindIndex(d => d.Id.Equals(entity.Id));
            if (index != -1)
                _cache[index] = entity;
        }
    }

}
