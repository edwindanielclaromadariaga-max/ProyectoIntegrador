using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using WinFormsApp1.DinamicStructure;
using WinFormsApp1.Domain;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Infraestructure
{
    internal class RepositorySeccion: IRepository<Seccion, string>, IUnidOfWork
    {
        private static RepositorySeccion _instance;
        private Repository<Seccion, string> _repository;

        public static RepositorySeccion GetInstancia(string path)
        {
            if (_instance == null)
            {
                _instance = new RepositorySeccion(path);
            }
            return _instance;
        }
        Lista<Seccion> _cache;
        private RepositorySeccion(string path)
        {
            using (StreamWriter sw = new StreamWriter(path, true))
            {
            }
            _repository = new Repository<Seccion, string>(path);
            _cache = _repository.GetAll().ToLista();
        }

        public void Add(Seccion seccion)
        {
            _cache.Add(seccion);
            _repository.Add(seccion);
            _repository.Commit();
        }

        public IEnumerable<Seccion> GetAll()
        {
            return _repository.GetAll();
        }

        public int Contar()
        {
            return _repository.GetAll().Count();
        }

        public void Update(Seccion entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(string id)
        {
            _cache.Remove(GetById(id));
            _repository.Delete(id);
        }

        public bool Exist(string id)
        {
            throw new NotImplementedException();
        }

        public Seccion GetById(string id)
        {
            _repository.GetById(id);
            return _cache.Find(p => p.Id == id);
        }
        public int Find(string id)
        {

            return _cache.FindIndex(p => p.Id.Equals(id));
        }

        public void Commit()
        {
            _repository.Commit();
        }
    }
}
