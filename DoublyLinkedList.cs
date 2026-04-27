using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPLAB8
{
    public class DoublyLinkedList<T> : IIterableCollection<T>
    {
        private Node<T> _head;
        private Node<T> _tail;
        private int _count;

        public DoublyLinkedList()
        {
            _head = null;
            _tail = null;
            _count = 0;
        }

        public int Count => _count;

        public void AddFirst(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (_head == null)
            {
                _head = _tail = newNode;
            }
            else
            {
                newNode.Next = _head;
                _head.Prev = newNode;
                _head = newNode;
            }
            _count++;
        }

        public void AddLast(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (_tail == null)
            {
                _head = _tail = newNode;
            }
            else
            {
                newNode.Prev = _tail;
                _tail.Next = newNode;
                _tail = newNode;
            }
            _count++;
        }

        public bool Remove(T data)
        {
            Node<T> current = _head;
            while (current != null)
            {
                if (current.Data.Equals(data))
                {
                    if (current.Prev != null)
                        current.Prev.Next = current.Next;
                    else
                        _head = current.Next;

                    if (current.Next != null)
                        current.Next.Prev = current.Prev;
                    else
                        _tail = current.Prev;

                    _count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public Node<T> Find(T data)
        {
            Node<T> current = _head;
            while (current != null)
            {
                if (current.Data.Equals(data))
                    return current;
                current = current.Next;
            }
            return null;
        }

        public IIterator<T> CreateIterator()
        {
            return new DoublyLinkedListIterator<T>(this);
        }

        private class DoublyLinkedListIterator<T> : IIterator<T>
        {
            private DoublyLinkedList<T> _list;
            private Node<T> _current;

            public DoublyLinkedListIterator(DoublyLinkedList<T> list)
            {
                _list = list;
                _current = null;
            }

            public T First()
            {
                _current = _list._head;
                return IsDone() ? default(T) : _current.Data;
            }

            public T Next()
            {
                if (IsDone()) throw new InvalidOperationException("Iterator is done.");
                _current = _current.Next;
                return IsDone() ? default(T) : _current.Data;
            }

            public bool IsDone()
            {
                return _current == null;
            }

            public T CurrentItem()
            {
                if (IsDone()) throw new InvalidOperationException("No current item.");
                return _current.Data;
            }
        }
    }

}
