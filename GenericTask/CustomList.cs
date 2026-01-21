using System;
using System.Collections.Generic;
using System.Text;
using GenericTask.Exceptions;
namespace GenericTask
{
    internal class CustomList<T>
    {
        public T[] items=new T[0];
        public void Add(T item)
        {
            Array.Resize(ref items, items.Length + 1);
            items[items.Length - 1]= item;
        }
        public void Remove(T index)
        {
            int removeIndex = Array.IndexOf(items, index);
            if (removeIndex < 0)
            {
                throw new NotFoundException("liste yoxdur");
            }
            else
            {
                for (int i = removeIndex; i < items.Length - 1; i++)
                {
                    items[i] = items[i + 1];
                }
                Array.Resize(ref items, items.Length - 1);
            }
        }
        public void  Clear()
        {
            items = new T[0];
        }
       public int  Count()
        {
            return items.Length;
        }
        public bool Contains(T item)
        {
            foreach(var listitem in items)
            {
                if (listitem.Equals(item))
                    return true;
            }
            return false;
        }
    }
}
