using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface IUnidOfWork
    {
        void Commit();
    }
}
