
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Martijn.Extensions.JSON.AsyncLinq
{
    public static class AsyncLinqExtensions
    {
        public async static Task<IEnumerable<T>> WhenAll<T>(this IEnumerable<Task<T>> enumerable)
        {
            return (await Task.WhenAll(enumerable));
        }

        public static Task WhenAll(this IEnumerable<Task> enumerable)
        {
            return (Task.WhenAll(enumerable));
        }

        public async static IAsyncEnumerable<T> ToIAsyncEnumberable<T>(this IEnumerable<Task<T>> enumerable)
        {
            foreach (var item in enumerable)
            {
                var res = await item;
                yield return res;
            }
        }

        public static async Task Foreach<T>(this IAsyncEnumerable<T> IEnumerable, Action<T> func)
        {
            await foreach (var item in IEnumerable)
            {
                func(item);
            }
        }

        public static async IAsyncEnumerable<V> Select<T,V>(this IAsyncEnumerable<T> enumerable, Func<T,V> func) {
            await foreach (var item in enumerable)
            {
                yield return func(item);
            }
        }

        public static async Task<List<T>> ToList<T>(this IAsyncEnumerable<T> enumerable)
        {
            List<T> res = new List<T>();
            await foreach (var item in enumerable)
            {
                res.Add(item);
            }
            return res;
        }

        public static async Task<T> First<T>(this IAsyncEnumerable<T> enumerable, Func<T, bool> func)
        {
            await foreach (var item in enumerable)
            {
                if (func(item))
                {
                    return item;
                }
            }

            throw new InvalidOperationException("Sequence contains no matching element");
        }

        public static Task<T> First<T>(this IAsyncEnumerable<T> enumerable) => enumerable.First(i => true);

        public static async IAsyncEnumerable<Y> SelectMany<T, Y>(this IAsyncEnumerable<T> enumerable, Func<T, IEnumerable<Y>> func)
        {
            await foreach (var item in enumerable)
            {
                foreach (var actualItem in func(item))
                {
                    yield return actualItem;
                }
            }
        }

        public static async IAsyncEnumerable<T> TakeWhile<T>(this IAsyncEnumerable<T> enumerable, Func<T, bool> func)
        {
            await foreach (var item in enumerable)
            {
                if (!func(item))
                {
                    break;
                }
                yield return item;
            }
        }

        public static async IAsyncEnumerable<T> Take<T>(this IAsyncEnumerable<T> items, int amount)
        {
            if (amount <= 0)
            {
                yield break;
            }

            int taken = 0;
            await foreach (var item in items)
            {
                yield return item;
                if (++taken == amount)
                {
                    yield break;
                }
            }
        }

        public static async IAsyncEnumerable<T> Where<T>(this IAsyncEnumerable<T> items, Func<T, bool> function)
        {
            await foreach (var item in items)
            {
                if (function(item))
                {
                    yield return item;
                }
            }
        }

        public static IAsyncEnumerable<T> NotNull<T>(this IAsyncEnumerable<T?> items) => items.Where(i => i != null)!;

        public static async IAsyncEnumerable<T> TakeWhile<T>(this IAsyncEnumerable<T> items, Func<T, int, bool> function)
        {
            int index = -1;
            await foreach (var item in items)
            {
                index++;
                if (!function(item, index))
                {
                    yield break;
                }
                yield return item;
            }
        }

        public static async IAsyncEnumerable<Y> OfType<Y, T>(this IAsyncEnumerable<T> items)
        {
            await foreach (var item in items)
            {
                if (item is Y res)
                {
                    yield return res;
                }
            }
        }

        public static async IAsyncEnumerable<T> SelectAsync<T, Y>(this IAsyncEnumerable<Y> source, Func<Y, Task<T>> func)
        {
            await foreach (var item in source)
            {
                yield return await func(item);
            }
        }

        public static async Task<T> GetOrCalculate<Key, T>(this IDictionary<Key, T> dict, Key key, Func<Key, Task<T>> func)
        {
            if (!dict.TryGetValue(key, out var value))
            {
                value = await func(key);
                dict.Add(key, value);
            }
            return value;
        }

        /// <summary>Awaits the tasks in batches of <paramref name="maxDegreeOfParallelism"/>, in order.</summary>
        public static async Task<IEnumerable<T>> WhenAll<T>(this IEnumerable<Task<T>> source, int maxDegreeOfParallelism)
        {
            var results = new List<T>();
            var batch = new List<Task<T>>(maxDegreeOfParallelism);
            foreach (var task in source)
            {
                batch.Add(task);
                if (batch.Count == maxDegreeOfParallelism)
                {
                    results.AddRange(await Task.WhenAll(batch));
                    batch.Clear();
                }
            }
            results.AddRange(await Task.WhenAll(batch));
            return results;
        }
    }

}