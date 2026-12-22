// Alteration of: https://csharpindepth.com/articles/Singleton
public class Singleton<T> where T : class, new()
{
    private T instance = null;
    private readonly object padlock = new();

    public T Instance
    {
        get
        {
            lock (padlock)
            {
                return instance ??= new();
            }
        }
    }
}
