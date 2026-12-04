using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using WinFormsApp1.DinamicStructure;
using WinFormsApp1.Domain;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Infraestructure
{
    internal class RepositoryEspacio : IRepository<Espacio, string>
    {
        private static RepositoryEspacio _instance;
        public static int numeroEspacios = 0;

        public static RepositoryEspacio GetInstancia(string path)
        {
            if (_instance == null)
            {
                _instance = new RepositoryEspacio(path);
            }
            return _instance;
        }

        private Lista<Espacio> cache;
        private Repository<Espacio, string> _repository;

        public RepositoryEspacio(string path)
        {
            if (!File.Exists(path))
            {
                File.Create(path).Close();
            }
            _repository = new Repository<Espacio, string>(path);
            cache = _repository.GetAll().ToLista();

            if (cache.Count == 0)
            {
            }
        }
        public void Add(Espacio entity)
        {
            cache.Add(entity);
            _repository.Add(entity);
        }

        public void Delete(string id)
        {
            cache.Remove(GetById(id));
            _repository.Delete(id);
        }

        public bool Exist(string id)
        {
            _repository.Exist(id);
            return cache.Exists(p => p.Id == id);
        }

        public IEnumerable<Espacio> GetAll()
        {
            _repository.GetAll();
            return cache;
        }

        public Espacio GetById(string id)
        {
            _repository.GetById(id);
            return cache.Find(p => p.Id == id);
        }

        public int Find(string id)
        {
            return cache.FindIndex(p => p.Id == id);
        }

        public void Update(Espacio entity)
        {
            int idex = Find(entity.Id);
            if (idex != -1)
            {
                cache[idex] = entity;
            }
            _repository.Update(entity);
        }

        public void Commit()
        {
            _repository.Commit();
        }

        public bool EspacioOcupado(string id)
        {
            foreach (Espacio e in cache)
            {
                if (e.Id == id)
                {
                    return !e.Avaliable;
                }
            }
            return false;
        }

        public string AsignarEspacio(Vehiculo.TipoVehiculo tipo, string placa)
        {
            foreach (Espacio e in cache)
            {
                if (e.Avaliable && e.Tipo == tipo)
                {
                    e.Avaliable = false;
                    e.PlacaActual = placa;
                    Update(e);
                    return e.Id;
                }
            }
            return string.Empty;
        }

        public void LiberarEspacio(string placa)
        {
            foreach (Espacio e in cache)
            {
                if (e.PlacaActual == placa)
                {
                    e.Avaliable = true;
                    e.PlacaActual = string.Empty;
                    Update(e);
                    return;
                }
            }
        }
        public int Contar()
        {
            return cache.Count;
        }
        public int ContarDisponibles()
        {
            return cache.Count(e => e.Avaliable);
        }
        private void CrearEspaciosIniciales()
        {
            for (int i = 1; i <= 10; i++)
            {
                CrearEspacio("C" + i, Vehiculo.TipoVehiculo.Carro);
            }
            for (int i = 1; i <= 10; i++)
            {
                CrearEspacio("M" + i, Vehiculo.TipoVehiculo.Moto);
            }
                
            for (int i = 1; i <= 10; i++)
            {
                CrearEspacio("B" + i, Vehiculo.TipoVehiculo.Cicla);
            }


            Commit();
        }

        private void CrearEspacio(string id, Vehiculo.TipoVehiculo tipo)
        {
            Espacio e = Espacio.Create();
            e.Id = id;
            e.Tipo = tipo;
            e.Avaliable = true;
            e.PlacaActual = string.Empty;
            Add(e);
        }


        public bool HayDisponible(Vehiculo.TipoVehiculo tipo)
        {
            return cache.Exists(e => e.Avaliable && e.Tipo == tipo);
        }

        public IEnumerable<Espacio> GetByEspacio(string IdSeccion)
        {
            return cache.Where(a => a.Seccion == IdSeccion);
        }
        public int ContarDisponibles(Vehiculo.TipoVehiculo tipo)
        {
            return cache.Count(e => e.Avaliable && e.Tipo == tipo);
        }
    }
}
