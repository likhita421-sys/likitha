using com.speechify;
using Xunit;

namespace com.speechify.test;

public class LruCacheTest
{
    [Fact]
    public void GetShouldReturnValueForExistingKey()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(10));
        lruCache.Set("foo", "bar");
        Assert.Equal("bar", lruCache.Get("foo"));
    }

    [Fact]
    public void GetShouldReturnNullForNonExistentKey()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(10));
        lruCache.Set("foo", "bar");
        Assert.Null(lruCache.Get("bar"));
        Assert.Null(lruCache.Get(""));
    }

    [Fact]
    public void GetShouldReturnValueForManyExistingKeys()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(10));
        lruCache.Set("foo", "foo");
        lruCache.Set("baz", "baz");
        Assert.Equal("foo", lruCache.Get("foo"));
        Assert.Equal("baz", lruCache.Get("baz"));
    }

    [Fact]
    public void GetShouldReturnNullForKeyNotFittingMaxItemsCount()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(1));
        lruCache.Set("foo", "bar");
        lruCache.Set("baz", "bar");
        Assert.Null(lruCache.Get("foo"));
        Assert.Equal("bar", lruCache.Get("baz"));
    }

    [Fact]
    public void GetShouldReturnValueForRecreatedKeyAfterItWasPreviouslyRemoved()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(1));
        lruCache.Set("foo", "bar");
        lruCache.Set("baz", "bar");
        lruCache.Set("foo", "bar");
        Assert.Equal("bar", lruCache.Get("foo"));
        Assert.Null(lruCache.Get("baz"));
    }

    [Fact]
    public void SetShouldRemoveOldestKeyOnReachingMaxItemsCountIfNoGetOrHasBeenUsed()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(1));
        lruCache.Set("foo", "bar");
        lruCache.Set("baz", "bar");
        Assert.Null(lruCache.Get("foo"));
        Assert.Equal("bar", lruCache.Get("baz"));
    }

    [Fact]
    public void SetShouldReplaceExistingValueAndValuesForAllKeysAreKeptWhenCacheLimitIsReached()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(3));
        lruCache.Set("bax", "par");
        lruCache.Set("foo", "bar1");
        lruCache.Set("foo", "bar2");
        lruCache.Set("foo", "bar3");
        lruCache.Set("baz", "bar");

        Assert.Equal("bar3", lruCache.Get("foo"));
        Assert.Equal("par", lruCache.Get("bax"));
        Assert.Equal("bar", lruCache.Get("baz"));
    }

    [Fact]
    public void SetShouldRemoveLeastRecentlyUsedKeyOnReachingMaxItemsCount()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(2));
        lruCache.Set("foo", "bar");
        lruCache.Set("bar", "bar");
        lruCache.Get("foo");
        lruCache.Set("baz", "bar");

        Assert.Equal("bar", lruCache.Get("foo"));
        Assert.Null(lruCache.Get("bar"));
        Assert.Equal("bar", lruCache.Get("baz"));
    }

    [Fact]
    public void ItemIsConsideredAccessedWhenGetIsCalled()
    {
        var lruCache = LRUCacheProvider.CreateLRUCache<string>(new CacheLimits(2));
        lruCache.Set("1key", "1value");
        lruCache.Set("2key", "2value");

        lruCache.Get("1key");
        lruCache.Set("3key", "3value");

        Assert.Equal("1value", lruCache.Get("1key"));
    }
}

