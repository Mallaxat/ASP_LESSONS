namespace Lessons.Caching;

//Паттерн стратегия, если ключа нет, то будет использоваться функция factory
public interface iCacheStategy
{
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory);
    
}