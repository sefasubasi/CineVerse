using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EFActorDal:GenericRepository<Actor>, IActorDal
    {
        public EFActorDal(CineverseContext context) : base(context)
        {
        }
    }
}
