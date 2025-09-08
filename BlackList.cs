
public class BlackList
{
    private List<string> items = new List<string>();
    public void Add(string item)
    {
        if (!items.Contains(item))
        {
            items.Add(item);
        }
    }
    public void Remove(string item)
    {
        items.Remove(item);
    }
    public bool Contains(string item)
    {
        return items.Contains(item);
    }
    public void PrintAll()
    {
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
    public bool checkProcess(string name)
    {
        foreach (var item in items)
        {
            if (item == name)
            {
                return true;
            }
        }
        return false;
    }
}


