using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Martijn.Extensions.V2.Memory;
using Martijn.Extensions.V2.Text;
using NUnit.Framework;

namespace ExtensionsV2Test
{
    /// <summary>What AsyncMemory and Print write and accept.</summary>
    public class JsonTest
    {
        private class FakeMemory : AsyncMemory
        {
            public readonly Dictionary<string, string> Files = new Dictionary<string, string>();

            public FakeMemory(JsonSerializerOptions options = null) : base(options) { }

            public override Task<string> Read(string filename) => Task.FromResult(Files.TryGetValue(filename, out var text) ? text : "");

            public override Task WriteString(string filePath, string text)
            {
                Files[filePath] = text;
                return Task.CompletedTask;
            }
        }

        private class Stored
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonPropertyName("count")]
            public int Count { get; set; }

            public string Field = "not stored";
        }

        private static string Lines(params string[] lines) => string.Join(Environment.NewLine, lines);

        [Test]
        public async Task WritesIndentedWithNullsAndWithoutFields()
        {
            var memory = new FakeMemory();
            await memory.Write("a.json", new Stored { Count = 1 });
            Assert.That(memory.Files["a.json"], Is.EqualTo(Lines("{", "  \"name\": null,", "  \"count\": 1", "}")));
        }

        [Test]
        public async Task OptionsReplaceTheDefaults()
        {
            var memory = new FakeMemory(new JsonSerializerOptions { NumberHandling = JsonNumberHandling.AllowReadingFromString });
            await memory.Write("a.json", new Stored { Name = "n", Count = 1 });
            Assert.That(memory.Files["a.json"], Is.EqualTo("{\"name\":\"n\",\"count\":1}"));

            memory.Files["b.json"] = "{\"count\":\"2\"}";
            Assert.That((await memory.Read<Stored>("b.json")).Count, Is.EqualTo(2));
        }

        [Test]
        public async Task ReadingIsStrict()
        {
            var memory = new FakeMemory();
            memory.Files["number.json"] = "{\"count\":\"2\"}";
            Assert.ThrowsAsync<JsonException>(() => memory.Read<Stored>("number.json"));

            memory.Files["case.json"] = "{\"Count\":2,\"unknown\":true}";
            Assert.That((await memory.Read<Stored>("case.json")).Count, Is.EqualTo(0));
        }

        [Test]
        public async Task AnEmptyFileCountsAsMissing()
        {
            var memory = new FakeMemory();
            memory.Files["a.json"] = "";
            Assert.ThrowsAsync<FileNotFoundException>(() => memory.Read<Stored>("a.json"));
            Assert.That((await memory.Read("a.json", new Stored { Count = 3 })).Count, Is.EqualTo(3));
            Assert.That((await memory.Read<Stored>("a.json")).Count, Is.EqualTo(3));
        }

        [Test]
        public async Task StringsAreStoredAsTheyAre()
        {
            var memory = new FakeMemory();
            await memory.Write("a.txt", "not json");
            Assert.That(memory.Files["a.txt"], Is.EqualTo("not json"));
            Assert.That(await memory.Read<string>("a.txt"), Is.EqualTo("not json"));
        }

        [Test]
        public void PrintIsIndentedEscapedAndWithoutFields()
        {
            var original = Console.Out;
            var output = new StringWriter();
            Console.SetOut(output);
            try
            {
                new Stored { Name = "é<", Count = 1 }.Print();
            }
            finally
            {
                Console.SetOut(original);
            }
            Assert.That(output.ToString(), Is.EqualTo(Lines("{", "  \"name\": \"\\u00E9\\u003C\",", "  \"count\": 1", "}", "")));
        }
    }
}
