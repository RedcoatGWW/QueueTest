using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    class Queue
            <T>
    {
        private LinkedList<T> list = new LinkedList<T>();
        public void Enqueue(T item)
        {
            list.AddLast(item);
        }
        public T Dequeue()
        {
            if (list.Count == 0)
                throw new InvalidOperationException("Queue is empty.");
            T value = list.First.Value;
            list.RemoveFirst();
            return value;
        }
        public T Peek()
        {
            if (list.Count == 0)
                throw new InvalidOperationException("Queue is empty.");
            return list.First.Value;
        }
        public int Count
        {
            get { return list.Count; }
        }
    }
}