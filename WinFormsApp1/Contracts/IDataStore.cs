using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface IDataStore<T>
    {
        IEnumerable<T> loadAll();
        void SaveAll(IEnumerable<T> list);
    }
}
