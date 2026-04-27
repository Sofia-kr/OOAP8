using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPLAB8
{
    public interface IIterator<T>
    {
        T First();          // Перейти до першого елемента
        T Next();           // Перейти до наступного
        bool IsDone();      // Чи завершено обхід?
        T CurrentItem();    // Поточний елемент
    }
}
