namespace com.speechify;

/// <summary>
/// Use the provided com.speechify.LRUCacheProviderTest in `src/test/LruCacheTest.cs` to validate your
/// implementation.
///
/// You may:
///  - Read online API references for .NET standard library or collections.
/// You must not:
///  - Read guides about how to code an LRU cache.
/// </summary>
public class LRUCacheProvider
{
    public static ILRUCache<T> CreateLRUCache<T>(CacheLimits options)
    {
        return new LRUCache<T>(options);
    }
}

