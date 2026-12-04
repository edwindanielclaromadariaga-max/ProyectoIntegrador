using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface IEntity<TId>
    {
        TId Id { get; }
    }
}
