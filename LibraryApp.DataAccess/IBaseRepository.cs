namespace LibraryApp.DataAccess;

public interface IBaseRepository<T> where T : class
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    int Add(T entity);
    bool Update(T entity);
    bool Delete(int id);
}
