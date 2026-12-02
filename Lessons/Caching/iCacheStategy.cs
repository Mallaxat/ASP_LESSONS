namespace Lessons.Caching;

//Паттерн стратегия, если ключа нет, то будет использоваться функция factory
public interface ICacheStrategy
{
    Task<T> GetOrCreatAsync<T>(string key, Func<Task<T>> factory);
    
    Task InvalidateAsync(string key);
}