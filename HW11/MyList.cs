using System;

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4)
    {
    }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap));

        _buffer = new T[cap];
        _capacity = cap;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < _size)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (value == _capacity)
                return;

            Array.Resize(ref _buffer, value);
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            if (_size == Array.MaxLength)
                throw new OutOfMemoryException();

            Capacity = _capacity == 0 ? 4 : (int)Math.Min(2L * _capacity, Array.MaxLength);
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        CheckIndex(idx);
        int count = _size - idx - 1;
        Array.Copy(_buffer, idx + 1, _buffer, idx, count);
        _size--;
        Array.Clear(_buffer, _size, 1);
    }

    public T this[int idx]
    {
        get
        {
            CheckIndex(idx);
            return _buffer[idx];
        }
        set
        {
            CheckIndex(idx);
            _buffer[idx] = value;
        }
    }

    private void CheckIndex(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new ArgumentOutOfRangeException(nameof(idx));
    }
}
