using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface IFactorycs<T>
    {
        static abstract T Create();
        static abstract T Create(string textCsv);
    }
}
