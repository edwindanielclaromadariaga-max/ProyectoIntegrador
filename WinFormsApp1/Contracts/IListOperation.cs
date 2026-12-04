using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Contracts
{
    internal interface IListOperation<T>
    {
        int Count { get; }
        bool IsEmpty { get; }

        T? this[int index] { get; set; }

        void Add(T data);
        void AddRange(IEnumerable<T> items);

        void Delete(int index);
        void Delete(T data);
        bool Remove(T data);
        void RemoveAt(int index);
        void Clear();

        T? ElementAt(int index);
        void Set(int index, T data);

        bool Contains(T data);
        bool Exist(Predicate<T> check);
        bool Exists(Predicate<T> check);
        int FindIndex(Predicate<T> check);
        T? Find(Predicate<T> check);
        T? FirstOrDefault(Predicate<T> check);
        T[] ToArray();
    }
}

