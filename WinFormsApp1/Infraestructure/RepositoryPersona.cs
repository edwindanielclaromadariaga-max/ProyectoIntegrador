using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using WinFormsApp1.DinamicStructure;
using WinFormsApp1.Domain;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Infraestructure
{
    internal class RepositoryPersona : IRepository<Persona, long>
    {
        private static RepositoryPersona _instance;

        public static RepositoryPersona GetInstancia(string path)
        {
            if (_instance == null) 
            {
                _instance= new RepositoryPersona(path);
            }
            return _instance;
        }

        private Lista<Persona> _cache;
        private Repository<Persona, long> _repository;

        public RepositoryPersona(string path)
        {
            if (!File.Exists(path)){
                File.Create(path).Close();
            }
            _repository = new Repository<Persona,long>(path);
            _cache = _repository.GetAll().ToLista();
        }
        public void Add(Persona entity)
        {
            _cache.Add(entity);
            _repository.Add(entity);
        }

        public void Delete(long id)
        {
             _cache.Remove(GetById(id));
            _repository.Delete(id);
        }

        public bool Exist(long id)
        {
            _repository.Exist(id);
            return _cache.Exists(p  => p.Id == id);
        }

        public IEnumerable<Persona> GetAll()
        {
            _repository.GetAll();
            return _cache;
        }

        public Persona GetById(long id)
        {
            _repository.GetById(id);
            return _cache.Find(p => p.Id == id);
        }

        public int Find(long id)
        {
            return _cache.FindIndex(p => p.Id == id);
        }

        public void Update(Persona entity)
        {
            int idex = Find(entity.Id);
            if (idex != -1)
            {
                _cache[idex] = entity;
            }
            _repository.Update(entity);
        }

        public void Commit()
        {
            _repository.Commit();
        }
    }
}
