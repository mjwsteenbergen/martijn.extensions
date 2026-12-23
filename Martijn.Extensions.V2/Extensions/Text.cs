using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Martijn.Extensions.V2.Text
{
    public static class TextExtensions
    {
        private static readonly JsonSerializerOptions PrintOptions = new JsonSerializerOptions(JsonSerializerDefaults.General) { WriteIndented = true };

        public static void Print(this object obj)
        {
            Console.WriteLine(JsonSerializer.Serialize(obj, PrintOptions));
        }

        public static string Repeat(this string text, int amount) {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < amount; i++)
            {
                builder.Append(text);
            }

            return builder.ToString();
        }

        public static string Combine(this IEnumerable<string> items) => string.Concat(items);

        public static Stream ToStream(this string s) => new MemoryStream(Encoding.UTF8.GetBytes(s));
    }
}