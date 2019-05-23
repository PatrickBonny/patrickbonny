using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Nastya
{
   public static class ISorter
{
    public static IEnumerable<IComparable> Sort(IEnumerable<IComparable> collection)
    {
        var size = 0;
        foreach (var item in collection) //находится размер коллекции
        { ++size; }

       

            var array = collection.ToList();//преобразование колекции IEnumerable<IComparable> в List<IComparable>
                for (int i = 0; i < size - 1; i++)
                {
                    //поиск минимального числа
                    int min = i;
                    for (int j = i + 1; j <size; j++)
                    {
                     
                       if(array[j].CompareTo(array[min])<0)//эквивалентно if (mas[j] < mas[min])
                        {
                            min = j;
                        }
                    }
                    //обмен элементов
                   IComparable temp = array[min];
                   array[min] = array[i];
                    array[i] = temp;
                }

                IEnumerable<IComparable> res = array;//приведение list до IEnumerable
            return res;

       


    }
}
}
