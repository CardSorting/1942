/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Plumbing;

public interface IPoolable
{
    void Reset();
}

public class ObjectPool<T> where T : class, IPoolable, new()
{
    private readonly Stack<T> _available;
    private readonly int _maxSize;
    private int _created;
    
    public int AvailableCount => _available.Count;
    public int CreatedCount => _created;
    public int ActiveCount => _created - _available.Count;
    
    public ObjectPool(int initialSize = 16, int maxSize = 256)
    {
        _maxSize = maxSize;
        _available = new Stack<T>(initialSize);
        
        for (int i = 0; i < initialSize; i++)
        {
            _available.Push(new T());
            _created++;
        }
    }
    
    public T Acquire()
    {
        if (_available.Count > 0)
        {
            return _available.Pop();
        }
        
        if (_created < _maxSize)
        {
            _created++;
            return new T();
        }
        
        // Pool exhausted, create anyway but don't track
        return new T();
    }
    
    public void Release(T item)
    {
        if (item == null) return;
        
        item.Reset();
        
        if (_available.Count < _maxSize)
        {
            _available.Push(item);
        }
    }
    
    public void ReleaseAll(List<T> items)
    {
        foreach (var item in items)
        {
            Release(item);
        }
        items.Clear();
    }
}

// Generic pool for items without IPoolable constraint
public class GenericPool<T> where T : class, new()
{
    private readonly Stack<T> _available;
    private readonly Action<T>? _onReset;
    private readonly int _maxSize;
    private int _created;
    
    public int AvailableCount => _available.Count;
    
    public GenericPool(int initialSize = 16, int maxSize = 256, Action<T>? onReset = null)
    {
        _maxSize = maxSize;
        _onReset = onReset;
        _available = new Stack<T>(initialSize);
        
        for (int i = 0; i < initialSize; i++)
        {
            _available.Push(new T());
            _created++;
        }
    }
    
    public T Acquire()
    {
        if (_available.Count > 0)
        {
            return _available.Pop();
        }
        
        _created++;
        return new T();
    }
    
    public void Release(T item)
    {
        if (item == null) return;
        
        _onReset?.Invoke(item);
        
        if (_available.Count < _maxSize)
        {
            _available.Push(item);
        }
    }
}