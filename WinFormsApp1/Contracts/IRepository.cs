using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface IRepository<T,E> where T : class, IEntity<E>
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(E id);
        bool Exist(E id);
        T GetById(E id);
        IEnumerable<T> GetAll();
    }
}
