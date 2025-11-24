using DAL.Entities;
using DAL.Interfaces;
using DAL.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories
{
    public class FileRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly string _path;
        private readonly IDataProvider<T> _provider;
        private readonly List<T> _items;
        public FileRepository(string path, IDataProvider<T> provider)
        {
            _path = path;
            _provider = provider;
            _items = _provider.Load(path) ?? new List<T>();
        }
        public IEnumerable<T> GetAll() => _items.ToList();

        public T? GetById(int id) =>
            _items.FirstOrDefault(x => x.Id == id);
        public void Add(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (entity.Id == 0)
                entity.Id = _items.Any() ? _items.Max(x => x.Id) + 1 : 1;

            if (_items.Any(x => x.Id == entity.Id))
                throw new InvalidOperationException("Entity with the same ID already exists.");

            _items.Add(entity);
        }
        public void Update(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var index = _items.FindIndex(x => x.Id == entity.Id);
            if (index == -1)
                throw new InvalidOperationException("Entity not found.");

            _items[index] = entity;
        }
        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity == null)
                throw new InvalidOperationException("Entity not found.");

            _items.Remove(entity);
        }
        public void Save() =>
            _provider.Save(_path, _items);
    }
}