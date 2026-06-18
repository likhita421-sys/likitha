namespace com.speechify;

public class CacheLimits
{
    /// <summary>
    /// Maximum count of items (*inclusive*) that this cache is allowed to contain.
    /// </summary>
    public int MaxItemsCount { get; }

    public CacheLimits(int maxItemsCount)
    {
        MaxItemsCount = maxItemsCount;
    }
}

