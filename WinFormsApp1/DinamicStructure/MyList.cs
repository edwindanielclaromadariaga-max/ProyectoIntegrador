using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;

namespace WinFormsApp1.DinamicStructure
{
    internal class MyList
    {
        public class Node<T>
        {
            public T Data { get; set; }
            public Node<T>? Next { get; set; }
            public Node<T>? Back { get; set; }

            public Node(T data)
            {
                Data = data;
            }
        }

        public class Paginator<T> where T : class
        {
            public T Data { get; set; }
            public int Page { get; set; }
            public int TotalPage { get; set; }

            public Paginator(T data, int page, int totalPage)
            {
                Data = data;
                Page = page;
                TotalPage = totalPage;
            }
        }

        /// <summary>
        /// Lista doblemente enlazada propia. Expone los mismos metodos que usa el
        /// proyecto de System.Collections.Generic.List&lt;T&gt; para poder cambiar una por otra.
        /// </summary>
        public class Lista<T> : IListOperation<T>, IEnumerable<T> where T : class
        {
            private Node<T>? _head;
            private Node<T>? _last;
            private Node<T>? _current;

            private int _index;

            public int Count { get; private set; }

            public bool IsEmpty
            {
                get { return _head == null; }
            }

            public Lista()
            {
                Count = 0;
            }

            public Lista(IEnumerable<T> items) : this()
            {
                AddRange(items);
            }

            public Paginator<T>? moveToHead()
            {
                if (_head != null)
                {
                    _current = _head;
                    _index = 0;
                    return new Paginator<T>(_current.Data, _index + 1, Count);
                }
                return null;
            }

            public Paginator<T>? moveToLast()
            {
                if (_last != null)
                {
                    _current = _last;
                    _index = Count - 1;
                    return new Paginator<T>(_current.Data, _index + 1, Count);
                }
                return null;
            }

            public Paginator<T>? moveToRigth()
            {
                if (_current != null && _current.Next != null)
                {
                    _index++;
                    _current = _current.Next;
                    return new Paginator<T>(_current.Data, _index + 1, Count);
                }
                return null;
            }

            public Paginator<T>? moveToLeft()
            {
                if (_current != null && _current.Back != null)
                {
                    _index--;
                    _current = _current.Back;
                    return new Paginator<T>(_current.Data, _index + 1, Count);
                }
                return null;
            }

            public void Add(T data)
            {
                Node<T> n = new Node<T>(data);
                if (_last == null)
                {
                    _head = n;
                    _last = n;
                    _current = n;
                    _index = 0;
                }
                else
                {
                    n.Back = _last;
                    _last.Next = n;
                    _last = n;
                }
                Count++;
            }

            public void AddRange(IEnumerable<T> items)
            {
                foreach (T item in items)
                {
                    Add(item);
                }
            }

            private void Unlink(Node<T> node, int index)
            {
                if (node.Back != null) node.Back.Next = node.Next;
                else _head = node.Next;

                if (node.Next != null) node.Next.Back = node.Back;
                else _last = node.Back;

                Count--;

                if (_current == node)
                {
                    _current = node.Next ?? node.Back;
                    if (node.Next == null && _current != null) _index--;
                }
                else if (index < _index)
                {
                    _index--;
                }

                if (_current == null) _index = 0;

                node.Next = null;
                node.Back = null;
            }

            public void Delete(int index)
            {
                Node<T>? node = GetNode(index);
                if (node != null)
                {
                    Unlink(node, index);
                }
            }

            public void RemoveAt(int index)
            {
                if (index < 0 || index >= Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }
                Delete(index);
            }

            public bool Remove(T data)
            {
                Node<T>? temp = _head;
                int index = 0;
                while (temp != null)
                {
                    if (EqualityComparer<T>.Default.Equals(temp.Data, data))
                    {
                        Unlink(temp, index);
                        return true;
                    }
                    temp = temp.Next;
                    index++;
                }
                return false;
            }

            public void Delete(T data)
            {
                Remove(data);
            }

            public void Clear()
            {
                _head = null;
                _last = null;
                _current = null;
                _index = 0;
                Count = 0;
            }

            private Node<T>? GetNode(int index)
            {
                if (index < 0 || index >= Count)
                {
                    return null;
                }

                Node<T>? temp;
                if (index < Count / 2)
                {
                    temp = _head;
                    for (int i = 0; i < index; i++) temp = temp!.Next;
                }
                else
                {
                    temp = _last;
                    for (int i = Count - 1; i > index; i--) temp = temp!.Back;
                }
                return temp;
            }

            public T? this[int index]
            {
                get
                {
                    Node<T>? node = GetNode(index);
                    if (node == null) throw new ArgumentOutOfRangeException(nameof(index));
                    return node.Data;
                }
                set
                {
                    Node<T>? node = GetNode(index);
                    if (node == null) throw new ArgumentOutOfRangeException(nameof(index));
                    node.Data = value!;
                }
            }

            public T? ElementAt(int index)
            {
                Node<T>? node = GetNode(index);
                return node?.Data;
            }

            public void Set(int index, T data)
            {
                Node<T>? node = GetNode(index);
                if (node != null)
                {
                    node.Data = data;
                }
            }

            public bool Contains(T data)
            {
                Node<T> temp = _head;
                while (temp != null)
                {
                    if (EqualityComparer<T>.Default.Equals(temp.Data, data)) return true;
                    temp = temp.Next;
                }
                return false;
            }

            public int FindIndex(Predicate<T> check)
            {
                Node<T>? temp = _head;
                int index = 0;
                while (temp != null)
                {
                    if (check(temp.Data)) return index;
                    temp = temp.Next;
                    index++;
                }
                return -1;
            }

            public bool Exist(Predicate<T> check)
            {
                return FindIndex(check) != -1;
            }

            public bool Exists(Predicate<T> check)
            {
                return Exist(check);
            }

            public T? Find(Predicate<T> check)
            {
                Node<T>? temp = _head;
                while (temp != null)
                {
                    if (check(temp.Data)) return temp.Data;
                    temp = temp.Next;
                }
                return null;
            }

            public T? FirstOrDefault(Predicate<T> check)
            {
                return Find(check);
            }

            public Lista<T> FindAll(Predicate<T> check)
            {
                Lista<T> result = new Lista<T>();
                foreach (T item in this)
                {
                    if (check(item)) result.Add(item);
                }
                return result;
            }

            public T[] ToArray()
            {
                T[] array = new T[Count];
                int i = 0;
                foreach (T item in this)
                {
                    array[i++] = item;
                }
                return array;
            }

            public IEnumerator<T> GetEnumerator()
            {
                Node<T>? temp = _head;
                while (temp != null)
                {
                    yield return temp.Data;
                    temp = temp.Next;
                }
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }
    }

    internal static class ListaExtensions
    {
        public static MyList.Lista<T> ToLista<T>(this IEnumerable<T> source) where T : class
        {
            return new MyList.Lista<T>(source);
        }
    }
}