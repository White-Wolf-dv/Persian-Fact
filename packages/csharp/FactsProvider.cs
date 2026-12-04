using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersianFact
{
    public class Fact
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("topic")]
        public string Topic { get; set; } = "";

        [JsonPropertyName("topic_fa")]
        public string TopicFa { get; set; } = "";

        [JsonPropertyName("text")]
        public string Text { get; set; } = "";
    }

    public class FactsProvider
    {
        private readonly List<Fact> _facts;
        private readonly HashSet<int> _seenIds = new();
        private readonly Random _random = new();

        public FactsProvider(string jsonContent)
        {
            _facts = JsonSerializer.Deserialize<List<Fact>>(jsonContent) ?? new List<Fact>();
        }

        public static FactsProvider FromFile(string filePath)
        {
            return new FactsProvider(File.ReadAllText(filePath));
        }

        public static FactsProvider FromEmbeddedResource(string resourceName, Assembly? assembly = null)
        {
            assembly ??= Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"Resource '{resourceName}' not found.");
            using var reader = new StreamReader(stream);
            return new FactsProvider(reader.ReadToEnd());
        }

        public Fact? GetRandomFact(string? topic = null)
        {
            var pool = string.IsNullOrWhiteSpace(topic)
                ? _facts
                : _facts.Where(f =>
                    f.Topic.Equals(topic, StringComparison.OrdinalIgnoreCase) ||
                    f.TopicFa == topic).ToList();

            if (pool.Count == 0) return null;

            var unseen = pool.Where(f => !_seenIds.Contains(f.Id)).ToList();
            if (unseen.Count == 0)
            {
                foreach (var f in pool) _seenIds.Remove(f.Id);
                unseen = pool;
            }

            var picked = unseen[_random.Next(unseen.Count)];
            _seenIds.Add(picked.Id);
            return picked;
        }

        public List<(string En, string Fa)> GetTopics()
        {
            return _facts
                .Select(f => (f.Topic, f.TopicFa))
                .Distinct()
                .ToList();
        }

        public void ResetHistory()
        {
            _seenIds.Clear();
        }
    }
}
