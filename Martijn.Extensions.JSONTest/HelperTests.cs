using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Martijn.Extensions.JSON.AsyncLinq;
using Martijn.Extensions.JSON.Linq;
using Martijn.Extensions.JSON.Text;
using NUnit.Framework;

namespace Martijn.Extensions.JSONTest
{
    /// <summary>The helpers that came over from Atlas.</summary>
    [Category("NoInternet")]
    public class HelperTests
    {
        private static async IAsyncEnumerable<T> Async<T>(params T[] items)
        {
            foreach (var item in items)
            {
                await Task.Yield();
                yield return item;
            }
        }

        [Test]
        public async Task AsyncLinq()
        {
            Assert.That(await Async(1, 2, 3, 4).Take(2).ToList(), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(await Async(1, 2).Take(0).ToList(), Is.Empty);
            Assert.That(await Async(1, 2, 3, 4).Where(i => i % 2 == 0).ToList(), Is.EqualTo(new[] { 2, 4 }));
            Assert.That(await Async("a", null, "b").NotNull().ToList(), Is.EqualTo(new[] { "a", "b" }));
            Assert.That(await Async(5, 6, 7).TakeWhile((item, index) => index < 2).ToList(), Is.EqualTo(new[] { 5, 6 }));
            Assert.That(await Async<object>(1, "a", 2).OfType<int, object>().ToList(), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(await Async(1, 2).SelectAsync(i => Task.FromResult(i * 10)).ToList(), Is.EqualTo(new[] { 10, 20 }));
        }

        [Test]
        public async Task GetOrCalculateCalculatesOnce()
        {
            var dict = new Dictionary<string, int>();
            int calls = 0;
            Func<string, Task<int>> length = s => { calls++; return Task.FromResult(s.Length); };

            Assert.That(await dict.GetOrCalculate("abc", length), Is.EqualTo(3));
            Assert.That(await dict.GetOrCalculate("abc", length), Is.EqualTo(3));
            Assert.That(calls, Is.EqualTo(1));
        }

        [Test]
        public async Task WhenAllInBatchesKeepsOrderAndStartsEachTaskOnce()
        {
            int started = 0;
            var tasks = Enumerable.Range(0, 7).Select(async i => { started++; await Task.Yield(); return i; });

            Assert.That(await tasks.WhenAll(3), Is.EqualTo(Enumerable.Range(0, 7)));
            Assert.That(started, Is.EqualTo(7));
            Assert.That(await Enumerable.Empty<Task<int>>().WhenAll(3), Is.Empty);
        }

        [Test]
        public void Linq()
        {
            Assert.That(new[] { 1, 2, 3 }.Select((p, c, n) => $"{p}{c}{n}"), Is.EqualTo(new[] { "012", "123", "230" }));
            Assert.That(new[] { "a" }.Select((p, c, n) => $"{p}|{c}|{n}"), Is.EqualTo(new[] { "|a|" }));
            Assert.That(new int[0].Select((p, c, n) => c), Is.Empty);
            Assert.That(new[] { 'a', 'b' }.Combine(), Is.EqualTo("ab"));
            Assert.That(new[] { 1, 2, 1, 3 }.Without(1), Is.EqualTo(new[] { 2, 3 }));
            Assert.That(2.Map(i => i * 3), Is.EqualTo(6));
        }

        [Test]
        public void Text()
        {
            Assert.That(new[] { "a", "b" }.Combine(), Is.EqualTo("ab"));
            using var reader = new StreamReader("héllo".ToStream());
            Assert.That(reader.ReadToEnd(), Is.EqualTo("héllo"));
        }
    }
}
