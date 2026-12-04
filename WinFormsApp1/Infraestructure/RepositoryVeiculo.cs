using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using WinFormsApp1.DinamicStructure;
using static WinFormsApp1.DinamicStructure.MyList;
using WinFormsApp1.Domain;

namespace WinFormsApp1.Infraestructure
{
    internal class RepositoryVeiculo : IRepository<Vehiculo, string>
    {
        private static RepositoryVeiculo instancia;
        private string path;


        public static RepositoryVeiculo GetInstancia(string path)
        {
            if (instancia == null)
            {
                instancia = new RepositoryVeiculo(path);
            }
            return instancia;
        }

        public Lista<Vehiculo> cache;
        private Repository<Vehiculo, string> repository;

        public RepositoryVeiculo(string path)
        {
            if (!File.Exists(path)) 
            {
                File.Create(path).Close();
            }
            repository = new Repository<Vehiculo, string>(path);
            cache = repository.GetAll().ToLista();
            
        }
        public void Add(Vehiculo entity)
        {
            cache.Add(entity);
            repository.Add(entity);
        }
        public int Find(string id)
        {
            return cache.FindIndex(p => p.Id == id);
        }
        public void Delete(string id)
        {
            cache.Remove(GetById(id));
            repository.Delete(id);
        }

        public bool Exist(string id)
        {
            repository.Exist(id);
            return cache.Exists(p => p.Id == id);
        }

        public IEnumerable<Vehiculo> GetAll()
        {
            repository.GetAll();
            return cache;
        }
        public Lista<Vehiculo> GetByPersona(long idPersona)
        {
            return cache.Where(v => v.IdPersoma == idPersona).ToLista();
        }
        public Vehiculo GetById(string id)
        {
            repository.GetById(id);
            return cache.Find( p => p.Id == id);
        }

        public void Update(Vehiculo entity)
        {
            int index = Find(entity.Id);
            if (index != -1)
            {
                cache[index] = entity;
            }
            repository.Update(entity);
        }

        public void Commit()
        {
            repository.Commit();
        }
    }
}
