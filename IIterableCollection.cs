using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPLAB8
{
    public interface IIterableCollection<T>
    {
        IIterator<T> CreateIterator();
    }
}
