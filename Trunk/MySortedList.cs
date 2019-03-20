using System;
using System.Collections.Generic;
using System.Linq;

namespace QuickMotorV2
{
    public class MySortedList<T> where T : IComparable
    {
        /// <summary>
        /// List of items
        /// </summary>
        private readonly LinkedList<T> _list;

        /// <summary>
        /// Initializes a new instance of the <see cref="MySortedList&lt;T&gt;"/> class.
        /// </summary>
        public MySortedList()
        {
            _list = new LinkedList<T>();
            Count = 0;
        }

        /// <summary>
        /// Gets the head.
        /// </summary>
        public LinkedListNode<T> Head
        {
            get { return _list.First; }
        }

        /// <summary>
        /// Gets the count.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Toes the list.
        /// </summary>
        /// <returns></returns>
        public List<T> ToList()
        {
            return _list.ToList();
        }

        /// <summary>
        /// Removes the specified node.
        /// </summary>
        /// <param name="node">The node.</param>
        public void Remove(LinkedListNode<T> node)
        {
            _list.Remove(node);
            Count--;
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns></returns>
        public LinkedListNode<T> Add(T item)
        {
            LinkedListNode<T> current = _list.First;

            if (current == null)
            {
                _list.AddFirst(item);
                Count++;
                return _list.First;
            }

            while (current != null)
            {
                if (current.Value.CompareTo(item) >= 0)
                {
                    _list.AddBefore(current, item);
                    Count++;
                    return current.Previous;
                }

                current = current.Next;
            }


            _list.AddAfter(_list.Last, item);
            Count++;

            return _list.Last;
        }

        /// <summary>
        /// Finds the specified item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public LinkedListNode<T> Find(T item)
        {
            LinkedListNode<T> current = _list.First;

            while (current != null && !current.Value.Equals(item))
                current = current.Next;

            return current;
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public void Clear()
        {
            _list.Clear();
            Count = 0;
        }
    }
}