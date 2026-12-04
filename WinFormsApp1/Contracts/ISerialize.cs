using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface ISerialize<T>
    {
        static abstract T Deserialize(string textSCV);
        static abstract string Serialize(T obj);
    }
}
