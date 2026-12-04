using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using WinFormsApp1.DinamicStructure;
using WinFormsApp1.Domain;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Infraestructure
{
    internal class RepositorioRegistro : IRepository<Registro, long>
    {
        private static RepositorioRegistro _instance;
        private string path;

        

        public static RepositorioRegistro GetInstance(string path)
        {
            if (_instance == null)
            {
                _instance = new RepositorioRegistro(path);
            }
            return _instance;
        }
        private Lista<Registro> cache;
        private Repository<Registro, long> _repository;
        public RepositorioRegistro(string path)
        {
            if (!File.Exists(path)) 
            {
            File.Create(path).Close();
            }
            _repository = new Repository<Registro, long>(path);
            cache = _repository.GetAll().ToLista();
        }

        public int Contar()
        {
            return cache.Count(r => r.EstaAbierto);
        }


        public void Add(Registro entity)
        {
            cache.Add(entity);
            _repository.Add(entity);
        }

        public void Delete(long id)
        {
            cache.Remove(GetById(id));
            _repository.Delete(id);
        }

        public bool Exist(long id)
        {
            _repository.Exist(id);
            return cache.Exists(p => p.Id == id);
        }

        private int Find(long id)
        {
            return cache.FindIndex(p => p.Id == id);
        }
        public IEnumerable<Registro> GetAll()
        {
            _repository.GetAll();
            return cache;
        }

        public Registro GetById(long id)
        {
            _repository.GetById(id);
            return cache.Find(p => p.Id == id);
        }

        public void Update(Registro entity)
        {
            int index = Find(entity.Id);
            if (index != -1)
            {
                cache[index] = entity;
            }
            _repository.Update(entity);
        }
        public void Commit()
        {
            _repository.Commit();
        }
    }
}
