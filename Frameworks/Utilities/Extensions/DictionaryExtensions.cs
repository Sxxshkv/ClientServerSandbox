using System;
using System.Collections.Generic;

namespace Utilities.Extentions
{
    public static class DictionaryExtensions
    {
        public static IReadOnlyCollection<KeyValuePair<T1, T2>> RemoveAll<T1, T2>(this IDictionary<T1, T2> dict,
            Predicate<KeyValuePair<T1, T2>> match)
        {
            List<KeyValuePair<T1, T2>> toRemove = null;

            foreach (KeyValuePair<T1, T2> kv in dict)
            {
                if (match(kv))
                {
                    toRemove ??= new List<KeyValuePair<T1, T2>>();

                    toRemove.Add(kv);
                }
            }

            if (toRemove != null)
            {
                foreach ((T1 k, T2 _) in toRemove)
                {
                    dict.Remove(k);
                }
            }

            return toRemove;
        }

        public static bool TryFind<T1, T2>(this IDictionary<T1, T2> dict, Predicate<KeyValuePair<T1, T2>> match,
            out KeyValuePair<T1, T2> result)
        {
            foreach (KeyValuePair<T1, T2> kv in dict)
            {
                if (match(kv))
                {
                    result = kv;
                    return true;
                }
            }

            result = default(KeyValuePair<T1, T2>);
            return false;
        }
    }
}
