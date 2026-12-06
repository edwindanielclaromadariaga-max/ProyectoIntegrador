using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.DinamicStructure
{
    internal class NodeArbol<T>
    {
        public T Data { get; set; }
        public NodeArbol<T>? Left { get; set; }
        public NodeArbol<T>? Rigth { get; set; }

        public NodeArbol(T data)
        {
            Data = data;
        }
    }
    internal class ArbolBinarioBusqueda<T> : IEnumerable<T> where T : class
    {
        private NodeArbol<T>? Root { get; set; }
        public int Count { get; private set; }
        public bool IsEmpty => Root == null;
        private readonly Comparison<T> _comparison;
        public ArbolBinarioBusqueda(Comparison<T> comparison)
        {
            _comparison = comparison ?? throw new ArgumentNullException(nameof(comparison));
            Count = 0;
        }
        public void Clear()
        {
            Root = null;
            Count = 0;
        }
        public bool Search(T data)
        {
            return SearchRecursive(Root, data);
        }

        private bool SearchRecursive(NodeArbol<T>? current, T data)
        {
            if (current == null)
            {
                return false;
            }
            int cmp = _comparison(data, current.Data);

            if (cmp == 0)
            {
                return true;
            }
            if (cmp < 0)
            {
                return SearchRecursive(current.Left, data);
            }
            return SearchRecursive(current.Rigth, data);

        }

        public void Insert(T data)
        {
            Root = InsertRecursive(Root, data);
            Count++;
        }

        private NodeArbol<T>? InsertRecursive(NodeArbol<T>? current, T data)
        {
            if (current == null)
            {
                NodeArbol<T> nodeArbol = new NodeArbol<T>(data);
                return nodeArbol;
            }
            int cmp = _comparison(data, current.Data);

            if (cmp <= 0)
            {
                current.Left = InsertRecursive(current.Left, data);
            }
            else
            {
                current.Rigth  = InsertRecursive(current.Rigth, data);
            }

            return current;
        }
        //public List<T> PreOrder()
        //{
        //    List<T> elements = new List<T>();
        //    PreOrderRecursive(Root, elements);
        //    return elements;
        //}
        //private void PreOrderRecursive(NodeArbol<T>? current, List<T> elements)
        //{
        //    if (current == null) return;

        //    //Console.Write(current.Data); // Raiz
        //    elements.Add(current.Data);
        //    PreOrderRecursive(current.Left, elements);
        //    PreOrderRecursive(current.Rigth, elements);
        //}



        //public void PostOrder()
        //{
        //    PostOrderRecursive(Root);
        //}
        //private void PostOrderRecursive(NodeArbol<T>? current)
        //{
        //    if (current == null) return;

        //    PostOrderRecursive(current.Left);
        //    PostOrderRecursive(current.Rigth);
        //    Console.Write(current.Data); // Raiz
        //}

        //public Lista<T> PorNivel()
        //{
        //    Lista<T> elements = new Lista<T>();
        //    if (!IsEmpty)
        //    {
        //        Queue<NodeArbol<T>> queue = new Queue<NodeArbol<T>>();
        //        queue.Enqueue(Root!);

        //        while (queue.Count > 0)
        //        {
        //            NodeArbol<T> temp = queue.Dequeue();

        //            if (temp.Left != null)
        //            {
        //                queue.Enqueue(temp.Left);
        //            }

        //            if (temp.Rigth != null)
        //            {
        //                queue.Enqueue(temp.Rigth);
        //            }

        //            elements.Add(temp.Data);
        //        }
        //    }
        //    return elements;
        //}

        public string InOrder()
        {
            string result = "Elementos: [";
            InOrderRecursive(Root, ref result);

            return result+ "]";
        }
        private void InOrderRecursive(NodeArbol<T>? current, ref string result)
        {
            if (current == null) return;

            InOrderRecursive(current.Left, ref result);
            result += $"{current.Data}, "; // Raiz
            InOrderRecursive(current.Rigth, ref result);
        }

        public IEnumerator<T> GetEnumerator()
        {
            if (!IsEmpty)
            {
                Stack<NodeArbol<T>> stack = new Stack<NodeArbol<T>>();
                NodeArbol<T> temp = Root!;
                while (temp != null || stack.Count > 0)
                {
                    while (temp != null)
                    {
                        stack.Push(temp);
                        temp = temp.Left;
                    }

                    temp = stack.Pop();

                    yield return temp.Data;

                    temp = temp.Rigth;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
}
