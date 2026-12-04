using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Persistence
{
    internal class DataStore<T>:IDataStore<T> where T : class, IFactorycs<T>,ISerialize<T>
    {
        private string _path;

        public DataStore(string path)
        {
            _path = path;
        }

        public IEnumerable<T> loadAll()
        {
            Lista<T> list = new Lista<T>();
            using (StreamReader sr = new StreamReader(_path))
            {
                while (!sr.EndOfStream) 
                {
                    string line = sr.ReadLine()?? string.Empty;
                    if (string.IsNullOrEmpty(line))
                        continue;
                    list.Add(T.Create(line));

                }
            }
            return list;
        }

        public void SaveAll(IEnumerable<T> list)
        {
            StringBuilder sb = new StringBuilder();
            foreach (T item in list)
            {
                sb.AppendLine(T.Serialize(item));
            }
            using (StreamWriter sw = new StreamWriter(_path)) 
            {
                sw.Write(sb.ToString());
            }
        }
    }
}
