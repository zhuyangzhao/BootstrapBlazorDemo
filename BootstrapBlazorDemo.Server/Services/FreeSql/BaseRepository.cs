using FreeSql;

namespace BootstrapBlazorDemo.Server.Services.FreeSql;

public interface IBaseRepository<T> where T : class
{
    T? GetById(int id);
    List<T> GetAll();
    T Insert(T entity);
    T Update(T entity);
    bool Delete(int id);
    ISelect<T> Select { get; }
}

public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly IFreeSql _orm;
    protected readonly ISelect<T> _select;

    public BaseRepository(IFreeSql orm)
    {
        _orm = orm;
        _select = orm.Select<T>();
    }

    public virtual T? GetById(int id)
    {
        return _select.WhereDynamic(id).First();
    }

    public virtual List<T> GetAll()
    {
        return _select.ToList();
    }

    public virtual T Insert(T entity)
    {
        return _orm.Insert(entity).ExecuteInserted().First()!;
    }

    public virtual T Update(T entity)
    {
        _orm.Update<T>().SetSource(entity).ExecuteAffrows();
        return entity;
    }

    public virtual bool Delete(int id)
    {
        return _orm.Delete<T>().WhereDynamic(id).ExecuteAffrows() > 0;
    }

    public virtual ISelect<T> Select => _select;
}
