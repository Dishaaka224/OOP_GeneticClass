using System;
namespace OOP_GeneticClass;

public interface IEntity
{
    int Id { get; set; }
}

public class Book : IEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
}
public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? FindById(int id);
    bool Remove(int id);
    List<T> GetAll();
}

public class Repository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new();   
    public void Add(T item) => _items.Add(item);

    public T? FindById(int id)
    {
        foreach (var x in _items)
            if (x.Id == id)
                return x;      

        return default;        
    }

    public bool Remove(int id) => _items.RemoveAll(x => x.Id == id) > 0;

    public List<T> GetAll() => _items;
}