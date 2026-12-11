namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        void Insert(T entitiy);
        void Update(T entitiy);
        void Delete(T entitiy);
        List<T> GetAll();
        T GetById(int id);
    }
}
