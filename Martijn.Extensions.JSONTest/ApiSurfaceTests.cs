using System.Linq;
using NUnit.Framework;
using ParityTesting;

namespace Martijn.Extensions.JSONTest
{
    [Category("NoInternet")]
    public class ApiSurfaceTests
    {
        /// <summary>Helpers that only the System.Text.Json version has. They came from Atlas.</summary>
        private static readonly string[] Additions =
        {
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.GetOrCalculate`2(System.Collections.Generic.IDictionary`2[Key,T], Key, System.Func`2[Key,System.Threading.Tasks.Task`1[T]]) : System.Threading.Tasks.Task`1[T] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.NotNull`1(System.Collections.Generic.IAsyncEnumerable`1[T]) : System.Collections.Generic.IAsyncEnumerable`1[T] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.OfType`2(System.Collections.Generic.IAsyncEnumerable`1[T]) : System.Collections.Generic.IAsyncEnumerable`1[Y] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.SelectAsync`2(System.Collections.Generic.IAsyncEnumerable`1[Y], System.Func`2[Y,System.Threading.Tasks.Task`1[T]]) : System.Collections.Generic.IAsyncEnumerable`1[T] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.TakeWhile`1(System.Collections.Generic.IAsyncEnumerable`1[T], System.Func`3[T,System.Int32,System.Boolean]) : System.Collections.Generic.IAsyncEnumerable`1[T] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.Take`1(System.Collections.Generic.IAsyncEnumerable`1[T], System.Int32) : System.Collections.Generic.IAsyncEnumerable`1[T] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.WhenAll`1(System.Collections.Generic.IEnumerable`1[System.Threading.Tasks.Task`1[T]], System.Int32) : System.Threading.Tasks.Task`1[System.Collections.Generic.IEnumerable`1[T]] public static",
            "Martijn.Extensions.AsyncLinq.AsyncLinqExtensions.Where`1(System.Collections.Generic.IAsyncEnumerable`1[T], System.Func`2[T,System.Boolean]) : System.Collections.Generic.IAsyncEnumerable`1[T] public static",
            "Martijn.Extensions.Linq.LinqExtensions.Combine(System.Collections.Generic.IEnumerable`1[System.Char]) : System.String public static",
            "Martijn.Extensions.Linq.LinqExtensions.Map`2(TIn, System.Func`2[TIn,TOut]) : TOut public static",
            "Martijn.Extensions.Linq.LinqExtensions.Select`2(System.Collections.Generic.IEnumerable`1[TSource], System.Func`4[TSource,TSource,TSource,TResult]) : System.Collections.Generic.IEnumerable`1[TResult] public static",
            "Martijn.Extensions.Linq.LinqExtensions.Without`1(System.Collections.Generic.IEnumerable`1[T], T) : System.Collections.Generic.IEnumerable`1[T] public static",
            "Martijn.Extensions.Text.TextExtensions.Combine(System.Collections.Generic.IEnumerable`1[System.String]) : System.String public static",
            "Martijn.Extensions.Text.TextExtensions.ToStream(System.String) : System.IO.Stream public static",
        };

        [Test]
        public void PublicApiKeepsEverythingAndOnlyAddsTheHelpers()
        {
            var diff = ApiSurface.Diff(
                typeof(Martijn.Extensions.Memory.AsyncMemory).Assembly,
                typeof(Martijn.Extensions.JSON.Memory.AsyncMemory).Assembly);

            Assert.That(diff.Where(l => l.StartsWith("- ")), Is.Empty, "Public API lost members:\n" + string.Join("\n", diff));
            Assert.That(diff.Where(l => l.StartsWith("+ ")).Select(l => l.Substring(2)), Is.EquivalentTo(Additions), "Public API differs:\n" + string.Join("\n", diff));
        }
    }
}
