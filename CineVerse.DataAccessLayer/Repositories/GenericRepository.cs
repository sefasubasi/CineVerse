using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        private readonly CineverseContext _context;

        public GenericRepository(CineverseContext context)
        {
            _context = context;
        }

        public void Delete(T entitiy)
        {
            _context.Set<T>().Remove(entitiy);
            _context.SaveChanges();
        }

        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public void Insert(T entitiy)
        {
            _context.Set<T>().Add(entitiy);
            _context.SaveChanges();
        }

        public void Update(T entitiy)
        {
            _context.Set<T>().Update(entitiy);
            _context.SaveChanges();
        }
    }
}
