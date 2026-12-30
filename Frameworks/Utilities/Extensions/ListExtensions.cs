using System.Collections.Generic;

namespace Utilities.Extentions
{
    public static class ListExtensions
    {
        public static T ConsumeAt<T>(this List<T> list, int index)
        {
            T element = list[index];

            list.RemoveAt(index);

            return element;
        }
    }
}
