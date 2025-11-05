namespace ConsoleApp15;

internal class Manager<T> where T : BaseEntity
{
    List<T> List = new();
    public void Add(T entity)
    {
        foreach (var item in List)
        {
            if (item.Id == entity.Id)
            {
                Console.WriteLine($"\nId {entity.Id} olan obyekt artiq var.\n");
                return;
            }
        }

        List.Add(entity);
        Console.WriteLine($"Obyekt elave olundu: Id={entity.Id} ");
    }

    public void Remove(int id)
    {
        for (int i = 0; i < List.Count; i++)
        {
            if (List[i].Id == id) List.Remove(List[i]);
        }
        Console.WriteLine($"Obyekt silindi: Id= {id}");
    }
    public void Update(T entity)
    {
        for (int i = 0; i < List.Count; i++)
        {
            if (List[i].Id == entity.Id)
            {
                List[i] = entity;
                Console.WriteLine();
                Console.WriteLine($"Obyekt yenilendi: Id={entity.Id}");
                return;
            }
        }
        Console.WriteLine($"Id {entity.Id} olan obyekt tapilmadi.");
    }

    public T GetById(int id)
    {
        for (int i = 0; i < List.Count; i++)
        {
            if (List[i].Id == id)
            {
                Console.Write($"Tapildi: Id={List[i].Id}");
                if (List[i] is Product p)
                    Console.WriteLine($", Ad: {p.Name}, Qiymet: {p.Price}");
                return List[i];
            }
        }
        Console.WriteLine($"Id {id} olan obyekt tapilmadi.");
        return null;
    }

    public List<T> GetAll()
    {
        if (List.Count == 0)
        {
            Console.WriteLine("Siyahi boshdur");
        }
        else
        {
            for (int i = 0; i < List.Count; i++)
            {
                Console.Write($"Id={List[i].Id}");
                if (List[i] is Product p)
                    Console.WriteLine($", Ad={p.Name}, Qiymet={p.Price}");
                else
                    Console.WriteLine();
            }
        }
        return List;
    }
}
