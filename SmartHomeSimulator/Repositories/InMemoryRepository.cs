using System.Collections.Concurrent;
using System.Collections.Generic;
using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        private readonly ConcurrentDictionary<string, T> _store = new();

        public void Add(T item)
        {
            var idProp = item!.GetType().GetProperty("Id");
            if (idProp == null) return;
            var id = idProp.GetValue(item)?.ToString() ?? System.Guid.NewGuid().ToString();
            _store[id] = item;
        }

        public IEnumerable<T> GetAll() => _store.Values;

        public T? GetById(string id) => _store.TryGetValue(id, out var v) ? v : null;

        public void Remove(string id) => _store.TryRemove(id, out _);

        public void Update(T item)
        {
            var idProp = item!.GetType().GetProperty("Id");
            if (idProp == null) return;
            var id = idProp.GetValue(item)?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(id)) return;
            _store[id] = item;
        }
    }
}
