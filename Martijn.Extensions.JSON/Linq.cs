using System;
using System.Collections.Generic;
using System.Linq;

namespace Martijn.Extensions.JSON.Linq
{
    public static class LinqExtensions
    {
        public static string Combine(this IEnumerable<string> IEnumerable, string between)
        {
            return IEnumerable.Combine((i, j) => i + between + j);
        }

        public static T Combine<T>(this IEnumerable<T> IEnumerable, Func<T, T, T> func)
        {
            var count = 0;
            foreach (var item in IEnumerable)
            {
                count++;

                if (count > 2)
                {
                    break;
                }
            }

            if (count >= 2)
            {
                return IEnumerable.Aggregate(func);
            }
            else if (count == 1)
            {
                return IEnumerable.First();
            }
            else
            {
                return default(T);
            }
        }

        /// <summary>Executes <c>func</c> for each item in Enumerable</summary>
        public static void Foreach<T>(this IEnumerable<T> IEnumerable, Action<T> func)
        {
            foreach (var item in IEnumerable)
            {
                func(item);
            }
        }

        public static IEnumerable<T> Repeat<T>(this T item, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                yield return item;
            }
        }

        /// <summary>Removes all items in Enumerable not found in other</summary>
        public static IEnumerable<T> Complement<T>(this IEnumerable<T> me, IEnumerable<T> other)
        {
            return me.Where(i => !other.Contains(i));
        }

        public static IEnumerable<T> NotNull<T>(this IEnumerable<T> enumerable)
        {
            return enumerable.Where(i => i != null);
        }

        public static IEnumerable<List<T>> Subset<T>(this IEnumerable<T> list, int amountOfItems)
        {
            List<List<T>> cache = new List<List<T>>();

            foreach (var item in list)
            {
                cache = cache.Concat(cache.Select(i => i.Concat(new List<T> { item }).ToList())).Append(new List<T> { item }).ToList();
                foreach (var res in cache.Where(i => i.Count == amountOfItems))
                {
                    yield return res;
                }
                cache = cache.Where(i => i.Count < amountOfItems).ToList();
            }
        }

        public static IEnumerable<List<T>> Split<T>(this IEnumerable<T> list, int size)
        {
            if (size < 0) throw new ArgumentException(nameof(size) + " should be bigger than zero");
            List<T> subset = new List<T>();
            foreach (var item in list)
            {
                subset.Add(item);
                if (subset.Count >= size)
                {
                    yield return subset;
                    subset = new List<T>();
                }
            }

            if (subset.Count > 0)
            {
                yield return subset;
            }
        }

        public static IEnumerable<T> Distinct<T>(this IEnumerable<T> IEnumerable)
        {
            return IEnumerable.Distinct((i,j) => i?.Equals(j) ?? j?.Equals(i) ?? true, (i) => i?.GetHashCode() ?? 0);
        }

        public static IEnumerable<T> Distinct<T>(this IEnumerable<T> IEnumerable, Func<T, T, bool> equals, Func<T, int> hash)
        {
            return IEnumerable.Distinct(new Comparerr<T>(equals, hash));
        }

        public class Comparerr<T> : IEqualityComparer<T>
        {
            private readonly Func<T, T, bool> equals;
            private readonly Func<T, int> hash;

            public Comparerr(Func<T, T, bool> equals, Func<T, int> hash)
            {
                this.equals = equals;
                this.hash = hash;
            }

            public bool Equals(T x, T y)
            {
                return equals(x, y);
            }

            public int GetHashCode(T obj)
            {
                return hash(obj);
            }
        }

        /// <summary>Calls <paramref name="function"/> with each item and its neighbours (default before the first and after the last).</summary>
        public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource?, TSource, TSource?, TResult> function)
        {
            using var iterator = source.GetEnumerator();
            if (!iterator.MoveNext())
            {
                yield break;
            }

            TSource? previous = default;
            TSource current = iterator.Current;
            while (iterator.MoveNext())
            {
                var next = iterator.Current;
                yield return function(previous, current, next);
                previous = current;
                current = next;
            }
            yield return function(previous, current, default);
        }

        public static string Combine(this IEnumerable<char> items) => new string(items.ToArray());

        public static IEnumerable<T> Without<T>(this IEnumerable<T> source, T item) => source.Where(i => !Equals(i, item));

        public static TOut Map<TOut, TIn>(this TIn ins, Func<TIn, TOut> func) => func(ins);
    }

}