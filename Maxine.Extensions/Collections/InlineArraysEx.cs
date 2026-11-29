#nullable enable
using System.Runtime.CompilerServices;
using System.Text;
using System.Collections;

namespace Maxine.Extensions.Collections;

/// <typeparam name="T" />
[InlineArray(2)]
[CollectionBuilder(typeof(InlineArray2ExBuilder), "Create")]
public struct InlineArray2Ex<T> : IEquatable<InlineArray2Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray2<T>(in InlineArray2Ex<T> array)
        => Unsafe.As<InlineArray2Ex<T>, InlineArray2<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray2Ex<T>(in InlineArray2<T> array)
        => Unsafe.As<InlineArray2<T>, InlineArray2Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 2; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray2Ex<T> other)
            return false;

        for (var i = 0; i < 2; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray2Ex<T> other)
    {
        for (var i = 0; i < 2; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 2; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 2; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray2<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray2<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 2)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray2Builder), "Create")]
public struct SafeInlineArray2<T> : IEquatable<SafeInlineArray2<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 2)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 2)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray2<T>(in SafeInlineArray2<T> array)
        => Unsafe.As<SafeInlineArray2<T>, InlineArray2<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray2<T>(in InlineArray2<T> array)
        => Unsafe.As<InlineArray2<T>, SafeInlineArray2<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray2Ex<T>(in SafeInlineArray2<T> array)
        => Unsafe.As<SafeInlineArray2<T>, InlineArray2Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray2<T>(in InlineArray2Ex<T> array)
        => Unsafe.As<InlineArray2Ex<T>, SafeInlineArray2<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 2; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray2Ex<T> other)
            return false;

        for (var i = 0; i < 2; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray2<T> other)
    {
        for (var i = 0; i < 2; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 2; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 2; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray2<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray2<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 2)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray2ExBuilder
{
    public static InlineArray2Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 2)
            ThrowArgumentException();

        var array = new InlineArray2Ex<T>();
        array[0] = span[0];
        array[1] = span[1];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 2.", nameof(span));
        }
    }
}

public static class SafeInlineArray2Builder
{
    public static SafeInlineArray2<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 2)
            ThrowArgumentException();

        var array = new SafeInlineArray2<T>
        {
            [0] = span[0],
            [1] = span[1],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 2.", nameof(span));
        }
    }
}

[InlineArray(3)]
[CollectionBuilder(typeof(InlineArray3ExBuilder), "Create")]
public struct InlineArray3Ex<T> : IEquatable<InlineArray3Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray3<T>(in InlineArray3Ex<T> array)
        => Unsafe.As<InlineArray3Ex<T>, InlineArray3<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray3Ex<T>(in InlineArray3<T> array)
        => Unsafe.As<InlineArray3<T>, InlineArray3Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 3; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray3Ex<T> other)
            return false;

        for (var i = 0; i < 3; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray3Ex<T> other)
    {
        for (var i = 0; i < 3; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 3; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 3; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray3<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray3<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 3)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray3Builder), "Create")]
public struct SafeInlineArray3<T> : IEquatable<SafeInlineArray3<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 3)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 3)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray3<T>(in SafeInlineArray3<T> array)
        => Unsafe.As<SafeInlineArray3<T>, InlineArray3<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray3<T>(in InlineArray3<T> array)
        => Unsafe.As<InlineArray3<T>, SafeInlineArray3<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray3Ex<T>(in SafeInlineArray3<T> array)
        => Unsafe.As<SafeInlineArray3<T>, InlineArray3Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray3<T>(in InlineArray3Ex<T> array)
        => Unsafe.As<InlineArray3Ex<T>, SafeInlineArray3<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 3; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray3Ex<T> other)
            return false;

        for (var i = 0; i < 3; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray3<T> other)
    {
        for (var i = 0; i < 3; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 3; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 3; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray3<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray3<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 3)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray3ExBuilder
{
    public static InlineArray3Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 3)
            ThrowArgumentException();

        var array = new InlineArray3Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 3.", nameof(span));
        }
    }
}

public static class SafeInlineArray3Builder
{
    public static SafeInlineArray3<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 3)
            ThrowArgumentException();

        var array = new SafeInlineArray3<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 3.", nameof(span));
        }
    }
}

[InlineArray(4)]
[CollectionBuilder(typeof(InlineArray4ExBuilder), "Create")]
public struct InlineArray4Ex<T> : IEquatable<InlineArray4Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray4<T>(in InlineArray4Ex<T> array)
        => Unsafe.As<InlineArray4Ex<T>, InlineArray4<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray4Ex<T>(in InlineArray4<T> array)
        => Unsafe.As<InlineArray4<T>, InlineArray4Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 4; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray4Ex<T> other)
            return false;

        for (var i = 0; i < 4; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray4Ex<T> other)
    {
        for (var i = 0; i < 4; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 4; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 4; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray4<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray4<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 4)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray4Builder), "Create")]
public struct SafeInlineArray4<T> : IEquatable<SafeInlineArray4<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 4)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 4)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray4<T>(in SafeInlineArray4<T> array)
        => Unsafe.As<SafeInlineArray4<T>, InlineArray4<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray4<T>(in InlineArray4<T> array)
        => Unsafe.As<InlineArray4<T>, SafeInlineArray4<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray4Ex<T>(in SafeInlineArray4<T> array)
        => Unsafe.As<SafeInlineArray4<T>, InlineArray4Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray4<T>(in InlineArray4Ex<T> array)
        => Unsafe.As<InlineArray4Ex<T>, SafeInlineArray4<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 4; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray4Ex<T> other)
            return false;

        for (var i = 0; i < 4; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray4<T> other)
    {
        for (var i = 0; i < 4; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 4; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 4; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray4<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray4<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 4)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray4ExBuilder
{
    public static InlineArray4Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 4)
            ThrowArgumentException();

        var array = new InlineArray4Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 4.", nameof(span));
        }
    }
}

public static class SafeInlineArray4Builder
{
    public static SafeInlineArray4<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 4)
            ThrowArgumentException();

        var array = new SafeInlineArray4<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 4.", nameof(span));
        }
    }
}

[InlineArray(5)]
[CollectionBuilder(typeof(InlineArray5ExBuilder), "Create")]
public struct InlineArray5Ex<T> : IEquatable<InlineArray5Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray5<T>(in InlineArray5Ex<T> array)
        => Unsafe.As<InlineArray5Ex<T>, InlineArray5<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray5Ex<T>(in InlineArray5<T> array)
        => Unsafe.As<InlineArray5<T>, InlineArray5Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 5; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray5Ex<T> other)
            return false;

        for (var i = 0; i < 5; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray5Ex<T> other)
    {
        for (var i = 0; i < 5; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 5; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 5; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray5<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray5<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 5)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray5Builder), "Create")]
public struct SafeInlineArray5<T> : IEquatable<SafeInlineArray5<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 5)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 5)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray5<T>(in SafeInlineArray5<T> array)
        => Unsafe.As<SafeInlineArray5<T>, InlineArray5<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray5<T>(in InlineArray5<T> array)
        => Unsafe.As<InlineArray5<T>, SafeInlineArray5<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray5Ex<T>(in SafeInlineArray5<T> array)
        => Unsafe.As<SafeInlineArray5<T>, InlineArray5Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray5<T>(in InlineArray5Ex<T> array)
        => Unsafe.As<InlineArray5Ex<T>, SafeInlineArray5<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 5; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray5Ex<T> other)
            return false;

        for (var i = 0; i < 5; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray5<T> other)
    {
        for (var i = 0; i < 5; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 5; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 5; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray5<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray5<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 5)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray5ExBuilder
{
    public static InlineArray5Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 5)
            ThrowArgumentException();

        var array = new InlineArray5Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 5.", nameof(span));
        }
    }
}

public static class SafeInlineArray5Builder
{
    public static SafeInlineArray5<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 5)
            ThrowArgumentException();

        var array = new SafeInlineArray5<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 5.", nameof(span));
        }
    }
}

[InlineArray(6)]
[CollectionBuilder(typeof(InlineArray6ExBuilder), "Create")]
public struct InlineArray6Ex<T> : IEquatable<InlineArray6Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray6<T>(in InlineArray6Ex<T> array)
        => Unsafe.As<InlineArray6Ex<T>, InlineArray6<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray6Ex<T>(in InlineArray6<T> array)
        => Unsafe.As<InlineArray6<T>, InlineArray6Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 6; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4], this[5]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray6Ex<T> other)
            return false;

        for (var i = 0; i < 6; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray6Ex<T> other)
    {
        for (var i = 0; i < 6; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 6; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 6; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray6<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray6<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 6)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray6Builder), "Create")]
public struct SafeInlineArray6<T> : IEquatable<SafeInlineArray6<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 6)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 6)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray6<T>(in SafeInlineArray6<T> array)
        => Unsafe.As<SafeInlineArray6<T>, InlineArray6<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray6<T>(in InlineArray6<T> array)
        => Unsafe.As<InlineArray6<T>, SafeInlineArray6<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray6Ex<T>(in SafeInlineArray6<T> array)
        => Unsafe.As<SafeInlineArray6<T>, InlineArray6Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray6<T>(in InlineArray6Ex<T> array)
        => Unsafe.As<InlineArray6Ex<T>, SafeInlineArray6<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 6; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4], this[5]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray6Ex<T> other)
            return false;

        for (var i = 0; i < 6; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray6<T> other)
    {
        for (var i = 0; i < 6; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 6; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 6; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray6<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray6<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 6)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray6ExBuilder
{
    public static InlineArray6Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 6)
            ThrowArgumentException();

        var array = new InlineArray6Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 6.", nameof(span));
        }
    }
}

public static class SafeInlineArray6Builder
{
    public static SafeInlineArray6<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 6)
            ThrowArgumentException();

        var array = new SafeInlineArray6<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 6.", nameof(span));
        }
    }
}

[InlineArray(7)]
[CollectionBuilder(typeof(InlineArray7ExBuilder), "Create")]
public struct InlineArray7Ex<T> : IEquatable<InlineArray7Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray7<T>(in InlineArray7Ex<T> array)
        => Unsafe.As<InlineArray7Ex<T>, InlineArray7<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray7Ex<T>(in InlineArray7<T> array)
        => Unsafe.As<InlineArray7<T>, InlineArray7Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 7; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4], this[5], this[6]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray7Ex<T> other)
            return false;

        for (var i = 0; i < 7; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray7Ex<T> other)
    {
        for (var i = 0; i < 7; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 7; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 7; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray7<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray7<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 7)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray7Builder), "Create")]
public struct SafeInlineArray7<T> : IEquatable<SafeInlineArray7<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 7)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 7)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray7<T>(in SafeInlineArray7<T> array)
        => Unsafe.As<SafeInlineArray7<T>, InlineArray7<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray7<T>(in InlineArray7<T> array)
        => Unsafe.As<InlineArray7<T>, SafeInlineArray7<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray7Ex<T>(in SafeInlineArray7<T> array)
        => Unsafe.As<SafeInlineArray7<T>, InlineArray7Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray7<T>(in InlineArray7Ex<T> array)
        => Unsafe.As<InlineArray7Ex<T>, SafeInlineArray7<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 7; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4], this[5], this[6]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray7Ex<T> other)
            return false;

        for (var i = 0; i < 7; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray7<T> other)
    {
        for (var i = 0; i < 7; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 7; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 7; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray7<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray7<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 7)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray7ExBuilder
{
    public static InlineArray7Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 7)
            ThrowArgumentException();

        var array = new InlineArray7Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 7.", nameof(span));
        }
    }
}

public static class SafeInlineArray7Builder
{
    public static SafeInlineArray7<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 7)
            ThrowArgumentException();

        var array = new SafeInlineArray7<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 7.", nameof(span));
        }
    }
}

[InlineArray(8)]
[CollectionBuilder(typeof(InlineArray8ExBuilder), "Create")]
public struct InlineArray8Ex<T> : IEquatable<InlineArray8Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray8<T>(in InlineArray8Ex<T> array)
        => Unsafe.As<InlineArray8Ex<T>, InlineArray8<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray8Ex<T>(in InlineArray8<T> array)
        => Unsafe.As<InlineArray8<T>, InlineArray8Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 8; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4], this[5], this[6], this[7]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray8Ex<T> other)
            return false;

        for (var i = 0; i < 8; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray8Ex<T> other)
    {
        for (var i = 0; i < 8; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 8; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 8; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray8<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray8<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 8)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray8Builder), "Create")]
public struct SafeInlineArray8<T> : IEquatable<SafeInlineArray8<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 8)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 8)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray8<T>(in SafeInlineArray8<T> array)
        => Unsafe.As<SafeInlineArray8<T>, InlineArray8<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray8<T>(in InlineArray8<T> array)
        => Unsafe.As<InlineArray8<T>, SafeInlineArray8<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray8Ex<T>(in SafeInlineArray8<T> array)
        => Unsafe.As<SafeInlineArray8<T>, InlineArray8Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray8<T>(in InlineArray8Ex<T> array)
        => Unsafe.As<InlineArray8Ex<T>, SafeInlineArray8<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 8; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this[0], this[1], this[2], this[3], this[4], this[5], this[6], this[7]);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray8Ex<T> other)
            return false;

        for (var i = 0; i < 8; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray8<T> other)
    {
        for (var i = 0; i < 8; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 8; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 8; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray8<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray8<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 8)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray8ExBuilder
{
    public static InlineArray8Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 8)
            ThrowArgumentException();

        var array = new InlineArray8Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 8.", nameof(span));
        }
    }
}

public static class SafeInlineArray8Builder
{
    public static SafeInlineArray8<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 8)
            ThrowArgumentException();

        var array = new SafeInlineArray8<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 8.", nameof(span));
        }
    }
}

[InlineArray(9)]
[CollectionBuilder(typeof(InlineArray9ExBuilder), "Create")]
public struct InlineArray9Ex<T> : IEquatable<InlineArray9Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray9<T>(in InlineArray9Ex<T> array)
        => Unsafe.As<InlineArray9Ex<T>, InlineArray9<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray9Ex<T>(in InlineArray9<T> array)
        => Unsafe.As<InlineArray9<T>, InlineArray9Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 9; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 9; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray9Ex<T> other)
            return false;

        for (var i = 0; i < 9; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray9Ex<T> other)
    {
        for (var i = 0; i < 9; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 9; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 9; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray9<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray9<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 9)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray9Builder), "Create")]
public struct SafeInlineArray9<T> : IEquatable<SafeInlineArray9<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 9)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 9)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray9<T>(in SafeInlineArray9<T> array)
        => Unsafe.As<SafeInlineArray9<T>, InlineArray9<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray9<T>(in InlineArray9<T> array)
        => Unsafe.As<InlineArray9<T>, SafeInlineArray9<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray9Ex<T>(in SafeInlineArray9<T> array)
        => Unsafe.As<SafeInlineArray9<T>, InlineArray9Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray9<T>(in InlineArray9Ex<T> array)
        => Unsafe.As<InlineArray9Ex<T>, SafeInlineArray9<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 9; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 9; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray9Ex<T> other)
            return false;

        for (var i = 0; i < 9; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray9<T> other)
    {
        for (var i = 0; i < 9; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 9; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 9; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray9<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray9<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 9)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray9ExBuilder
{
    public static InlineArray9Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 9)
            ThrowArgumentException();

        var array = new InlineArray9Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 9.", nameof(span));
        }
    }
}

public static class SafeInlineArray9Builder
{
    public static SafeInlineArray9<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 9)
            ThrowArgumentException();

        var array = new SafeInlineArray9<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 9.", nameof(span));
        }
    }
}

[InlineArray(10)]
[CollectionBuilder(typeof(InlineArray10ExBuilder), "Create")]
public struct InlineArray10Ex<T> : IEquatable<InlineArray10Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray10<T>(in InlineArray10Ex<T> array)
        => Unsafe.As<InlineArray10Ex<T>, InlineArray10<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray10Ex<T>(in InlineArray10<T> array)
        => Unsafe.As<InlineArray10<T>, InlineArray10Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 10; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 10; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray10Ex<T> other)
            return false;

        for (var i = 0; i < 10; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray10Ex<T> other)
    {
        for (var i = 0; i < 10; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 10; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 10; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray10<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray10<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 10)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray10Builder), "Create")]
public struct SafeInlineArray10<T> : IEquatable<SafeInlineArray10<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 10)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 10)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray10<T>(in SafeInlineArray10<T> array)
        => Unsafe.As<SafeInlineArray10<T>, InlineArray10<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray10<T>(in InlineArray10<T> array)
        => Unsafe.As<InlineArray10<T>, SafeInlineArray10<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray10Ex<T>(in SafeInlineArray10<T> array)
        => Unsafe.As<SafeInlineArray10<T>, InlineArray10Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray10<T>(in InlineArray10Ex<T> array)
        => Unsafe.As<InlineArray10Ex<T>, SafeInlineArray10<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 10; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 10; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray10Ex<T> other)
            return false;

        for (var i = 0; i < 10; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray10<T> other)
    {
        for (var i = 0; i < 10; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 10; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 10; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray10<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray10<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 10)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray10ExBuilder
{
    public static InlineArray10Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 10)
            ThrowArgumentException();

        var array = new InlineArray10Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 10.", nameof(span));
        }
    }
}

public static class SafeInlineArray10Builder
{
    public static SafeInlineArray10<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 10)
            ThrowArgumentException();

        var array = new SafeInlineArray10<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 10.", nameof(span));
        }
    }
}

[InlineArray(11)]
[CollectionBuilder(typeof(InlineArray11ExBuilder), "Create")]
public struct InlineArray11Ex<T> : IEquatable<InlineArray11Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray11<T>(in InlineArray11Ex<T> array)
        => Unsafe.As<InlineArray11Ex<T>, InlineArray11<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray11Ex<T>(in InlineArray11<T> array)
        => Unsafe.As<InlineArray11<T>, InlineArray11Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 11; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 11; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray11Ex<T> other)
            return false;

        for (var i = 0; i < 11; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray11Ex<T> other)
    {
        for (var i = 0; i < 11; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 11; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 11; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray11<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray11<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 11)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray11Builder), "Create")]
public struct SafeInlineArray11<T> : IEquatable<SafeInlineArray11<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
    private T t10;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 11)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 11)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray11<T>(in SafeInlineArray11<T> array)
        => Unsafe.As<SafeInlineArray11<T>, InlineArray11<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray11<T>(in InlineArray11<T> array)
        => Unsafe.As<InlineArray11<T>, SafeInlineArray11<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray11Ex<T>(in SafeInlineArray11<T> array)
        => Unsafe.As<SafeInlineArray11<T>, InlineArray11Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray11<T>(in InlineArray11Ex<T> array)
        => Unsafe.As<InlineArray11Ex<T>, SafeInlineArray11<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 11; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 11; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray11Ex<T> other)
            return false;

        for (var i = 0; i < 11; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray11<T> other)
    {
        for (var i = 0; i < 11; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 11; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 11; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray11<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray11<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 11)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray11ExBuilder
{
    public static InlineArray11Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 11)
            ThrowArgumentException();

        var array = new InlineArray11Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];
        array[10] = span[10];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 11.", nameof(span));
        }
    }
}

public static class SafeInlineArray11Builder
{
    public static SafeInlineArray11<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 11)
            ThrowArgumentException();

        var array = new SafeInlineArray11<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
            [10] = span[10],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 11.", nameof(span));
        }
    }
}

[InlineArray(12)]
[CollectionBuilder(typeof(InlineArray12ExBuilder), "Create")]
public struct InlineArray12Ex<T> : IEquatable<InlineArray12Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray12<T>(in InlineArray12Ex<T> array)
        => Unsafe.As<InlineArray12Ex<T>, InlineArray12<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray12Ex<T>(in InlineArray12<T> array)
        => Unsafe.As<InlineArray12<T>, InlineArray12Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 12; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 12; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray12Ex<T> other)
            return false;

        for (var i = 0; i < 12; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray12Ex<T> other)
    {
        for (var i = 0; i < 12; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 12; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 12; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray12<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray12<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 12)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray12Builder), "Create")]
public struct SafeInlineArray12<T> : IEquatable<SafeInlineArray12<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
    private T t10;
    private T t11;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 12)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 12)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray12<T>(in SafeInlineArray12<T> array)
        => Unsafe.As<SafeInlineArray12<T>, InlineArray12<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray12<T>(in InlineArray12<T> array)
        => Unsafe.As<InlineArray12<T>, SafeInlineArray12<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray12Ex<T>(in SafeInlineArray12<T> array)
        => Unsafe.As<SafeInlineArray12<T>, InlineArray12Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray12<T>(in InlineArray12Ex<T> array)
        => Unsafe.As<InlineArray12Ex<T>, SafeInlineArray12<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 12; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 12; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray12Ex<T> other)
            return false;

        for (var i = 0; i < 12; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray12<T> other)
    {
        for (var i = 0; i < 12; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 12; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 12; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray12<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray12<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 12)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray12ExBuilder
{
    public static InlineArray12Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 12)
            ThrowArgumentException();

        var array = new InlineArray12Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];
        array[10] = span[10];
        array[11] = span[11];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 12.", nameof(span));
        }
    }
}

public static class SafeInlineArray12Builder
{
    public static SafeInlineArray12<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 12)
            ThrowArgumentException();

        var array = new SafeInlineArray12<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
            [10] = span[10],
            [11] = span[11],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 12.", nameof(span));
        }
    }
}

[InlineArray(13)]
[CollectionBuilder(typeof(InlineArray13ExBuilder), "Create")]
public struct InlineArray13Ex<T> : IEquatable<InlineArray13Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray13<T>(in InlineArray13Ex<T> array)
        => Unsafe.As<InlineArray13Ex<T>, InlineArray13<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray13Ex<T>(in InlineArray13<T> array)
        => Unsafe.As<InlineArray13<T>, InlineArray13Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 13; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 13; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray13Ex<T> other)
            return false;

        for (var i = 0; i < 13; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray13Ex<T> other)
    {
        for (var i = 0; i < 13; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 13; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 13; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray13<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray13<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 13)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray13Builder), "Create")]
public struct SafeInlineArray13<T> : IEquatable<SafeInlineArray13<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
    private T t10;
    private T t11;
    private T t12;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 13)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 13)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray13<T>(in SafeInlineArray13<T> array)
        => Unsafe.As<SafeInlineArray13<T>, InlineArray13<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray13<T>(in InlineArray13<T> array)
        => Unsafe.As<InlineArray13<T>, SafeInlineArray13<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray13Ex<T>(in SafeInlineArray13<T> array)
        => Unsafe.As<SafeInlineArray13<T>, InlineArray13Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray13<T>(in InlineArray13Ex<T> array)
        => Unsafe.As<InlineArray13Ex<T>, SafeInlineArray13<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 13; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 13; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray13Ex<T> other)
            return false;

        for (var i = 0; i < 13; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray13<T> other)
    {
        for (var i = 0; i < 13; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 13; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 13; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray13<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray13<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 13)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray13ExBuilder
{
    public static InlineArray13Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 13)
            ThrowArgumentException();

        var array = new InlineArray13Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];
        array[10] = span[10];
        array[11] = span[11];
        array[12] = span[12];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 13.", nameof(span));
        }
    }
}

public static class SafeInlineArray13Builder
{
    public static SafeInlineArray13<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 13)
            ThrowArgumentException();

        var array = new SafeInlineArray13<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
            [10] = span[10],
            [11] = span[11],
            [12] = span[12],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 13.", nameof(span));
        }
    }
}

[InlineArray(14)]
[CollectionBuilder(typeof(InlineArray14ExBuilder), "Create")]
public struct InlineArray14Ex<T> : IEquatable<InlineArray14Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray14<T>(in InlineArray14Ex<T> array)
        => Unsafe.As<InlineArray14Ex<T>, InlineArray14<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray14Ex<T>(in InlineArray14<T> array)
        => Unsafe.As<InlineArray14<T>, InlineArray14Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 14; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 14; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray14Ex<T> other)
            return false;

        for (var i = 0; i < 14; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray14Ex<T> other)
    {
        for (var i = 0; i < 14; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 14; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 14; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray14<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray14<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 14)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray14Builder), "Create")]
public struct SafeInlineArray14<T> : IEquatable<SafeInlineArray14<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
    private T t10;
    private T t11;
    private T t12;
    private T t13;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 14)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 14)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray14<T>(in SafeInlineArray14<T> array)
        => Unsafe.As<SafeInlineArray14<T>, InlineArray14<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray14<T>(in InlineArray14<T> array)
        => Unsafe.As<InlineArray14<T>, SafeInlineArray14<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray14Ex<T>(in SafeInlineArray14<T> array)
        => Unsafe.As<SafeInlineArray14<T>, InlineArray14Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray14<T>(in InlineArray14Ex<T> array)
        => Unsafe.As<InlineArray14Ex<T>, SafeInlineArray14<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 14; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 14; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray14Ex<T> other)
            return false;

        for (var i = 0; i < 14; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray14<T> other)
    {
        for (var i = 0; i < 14; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 14; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 14; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray14<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray14<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 14)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray14ExBuilder
{
    public static InlineArray14Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 14)
            ThrowArgumentException();

        var array = new InlineArray14Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];
        array[10] = span[10];
        array[11] = span[11];
        array[12] = span[12];
        array[13] = span[13];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 14.", nameof(span));
        }
    }
}

public static class SafeInlineArray14Builder
{
    public static SafeInlineArray14<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 14)
            ThrowArgumentException();

        var array = new SafeInlineArray14<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
            [10] = span[10],
            [11] = span[11],
            [12] = span[12],
            [13] = span[13],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 14.", nameof(span));
        }
    }
}

[InlineArray(15)]
[CollectionBuilder(typeof(InlineArray15ExBuilder), "Create")]
public struct InlineArray15Ex<T> : IEquatable<InlineArray15Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray15<T>(in InlineArray15Ex<T> array)
        => Unsafe.As<InlineArray15Ex<T>, InlineArray15<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray15Ex<T>(in InlineArray15<T> array)
        => Unsafe.As<InlineArray15<T>, InlineArray15Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 15; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 15; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray15Ex<T> other)
            return false;

        for (var i = 0; i < 15; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray15Ex<T> other)
    {
        for (var i = 0; i < 15; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 15; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 15; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray15<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray15<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 15)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray15Builder), "Create")]
public struct SafeInlineArray15<T> : IEquatable<SafeInlineArray15<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
    private T t10;
    private T t11;
    private T t12;
    private T t13;
    private T t14;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 15)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 15)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray15<T>(in SafeInlineArray15<T> array)
        => Unsafe.As<SafeInlineArray15<T>, InlineArray15<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray15<T>(in InlineArray15<T> array)
        => Unsafe.As<InlineArray15<T>, SafeInlineArray15<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray15Ex<T>(in SafeInlineArray15<T> array)
        => Unsafe.As<SafeInlineArray15<T>, InlineArray15Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray15<T>(in InlineArray15Ex<T> array)
        => Unsafe.As<InlineArray15Ex<T>, SafeInlineArray15<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 15; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 15; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray15Ex<T> other)
            return false;

        for (var i = 0; i < 15; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray15<T> other)
    {
        for (var i = 0; i < 15; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 15; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 15; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray15<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray15<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 15)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray15ExBuilder
{
    public static InlineArray15Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 15)
            ThrowArgumentException();

        var array = new InlineArray15Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];
        array[10] = span[10];
        array[11] = span[11];
        array[12] = span[12];
        array[13] = span[13];
        array[14] = span[14];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 15.", nameof(span));
        }
    }
}

public static class SafeInlineArray15Builder
{
    public static SafeInlineArray15<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 15)
            ThrowArgumentException();

        var array = new SafeInlineArray15<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
            [10] = span[10],
            [11] = span[11],
            [12] = span[12],
            [13] = span[13],
            [14] = span[14],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 15.", nameof(span));
        }
    }
}

[InlineArray(16)]
[CollectionBuilder(typeof(InlineArray16ExBuilder), "Create")]
public struct InlineArray16Ex<T> : IEquatable<InlineArray16Ex<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t;
#nullable enable

    public static implicit operator InlineArray16<T>(in InlineArray16Ex<T> array)
        => Unsafe.As<InlineArray16Ex<T>, InlineArray16<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray16Ex<T>(in InlineArray16<T> array)
        => Unsafe.As<InlineArray16<T>, InlineArray16Ex<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 16; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 16; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray16Ex<T> other)
            return false;

        for (var i = 0; i < 16; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(InlineArray16Ex<T> other)
    {
        for (var i = 0; i < 16; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 16; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 16; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray16<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray16<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 16)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

/// <summary>
/// InlineArray types require emitting unsafe IL to access the fields directly, which is disallowed by Code Access
/// Security (CAS). This type is a safe wrapper around InlineArray that uses unsafe code to access the fields directly,
/// but does not require emitting unsafe IL at access time.
/// </summary>
[CollectionBuilder(typeof(SafeInlineArray16Builder), "Create")]
public struct SafeInlineArray16<T> : IEquatable<SafeInlineArray16<T>>, ISpanFormattable, IEnumerable<T>
{
#nullable disable
    private T t0;
    private T t1;
    private T t2;
    private T t3;
    private T t4;
    private T t5;
    private T t6;
    private T t7;
    private T t8;
    private T t9;
    private T t10;
    private T t11;
    private T t12;
    private T t13;
    private T t14;
    private T t15;
#nullable enable

    public unsafe T this[int index]
    {
        get
        {
            if (index < 0 || index >= 16)
            {
                ThrowNewIndexOutOfRangeException();
            }

            return Unsafe.Read<T>(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index));
        }
        set
        {
            if (index < 0 || index >= 16)
            {
                ThrowNewIndexOutOfRangeException();
            }

            Unsafe.Write(Unsafe.Add<T>(Unsafe.AsPointer(ref t0), index), value);
        }
    }

    private static void ThrowNewIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException();
    }


    public static implicit operator InlineArray16<T>(in SafeInlineArray16<T> array)
        => Unsafe.As<SafeInlineArray16<T>, InlineArray16<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray16<T>(in InlineArray16<T> array)
        => Unsafe.As<InlineArray16<T>, SafeInlineArray16<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator InlineArray16Ex<T>(in SafeInlineArray16<T> array)
        => Unsafe.As<SafeInlineArray16<T>, InlineArray16Ex<T>>(ref Unsafe.AsRef(in array));

    public static implicit operator SafeInlineArray16<T>(in InlineArray16Ex<T> array)
        => Unsafe.As<InlineArray16Ex<T>, SafeInlineArray16<T>>(ref Unsafe.AsRef(in array));

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (var i = 0; i < 16; i++)
        {
            if (i > 0)
                sb.Append(", ");
            sb.Append(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var i = 0; i < 16; i++)
            hash.Add(this[i]);

        return hash.ToHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not InlineArray16Ex<T> other)
            return false;

        for (var i = 0; i < 16; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public bool Equals(SafeInlineArray16<T> other)
    {
        for (var i = 0; i < 16; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
                return false;
        }

        return true;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new ValueStringBuilder();
        var handler = new ValueStringBuilder.ValueAppendInterpolatedStringHandler(-1, -1, sb, formatProvider);
        sb.Append('[');

        for (var i = 0; i < 16; i++)
        {
            if (i > 0)
                sb.Append(", ");

            handler.AppendFormatted(this[i]);
        }

        sb.Append(']');

        return sb.ToString();
    }

    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider
    )
    {
        var handler = new MemoryExtensions.TryWriteInterpolatedStringHandler(6, 4, destination, provider, out var shouldAppend);

        if (shouldAppend)
        {
            var formatString = new string(format);

            for (var i = 0; i < 16; i++)
            {
                if (i > 0)
                    handler.AppendLiteral(", ");
                handler.AppendFormatted(this[i], formatString);
            }

            return destination.TryWrite(provider, ref handler, out charsWritten);
        }

        charsWritten = 0;

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return new Enumerator(this);
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    public struct Enumerator(SafeInlineArray16<T> arr) : IEnumerator<T>
    {
        private readonly SafeInlineArray16<T> _arr = arr;
        private int _index = -1;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            _index++;

            if (_index >= 16)
                return false;

            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public T Current => _arr[_index];

        object? IEnumerator.Current => _arr[_index];
    }
}

public static class InlineArray16ExBuilder
{
    public static InlineArray16Ex<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 16)
            ThrowArgumentException();

        var array = new InlineArray16Ex<T>();
        array[0] = span[0];
        array[1] = span[1];
        array[2] = span[2];
        array[3] = span[3];
        array[4] = span[4];
        array[5] = span[5];
        array[6] = span[6];
        array[7] = span[7];
        array[8] = span[8];
        array[9] = span[9];
        array[10] = span[10];
        array[11] = span[11];
        array[12] = span[12];
        array[13] = span[13];
        array[14] = span[14];
        array[15] = span[15];

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 16.", nameof(span));
        }
    }
}

public static class SafeInlineArray16Builder
{
    public static SafeInlineArray16<T> Create<T>(ReadOnlySpan<T> span)
    {
        if (span.Length != 16)
            ThrowArgumentException();

        var array = new SafeInlineArray16<T>
        {
            [0] = span[0],
            [1] = span[1],
            [2] = span[2],
            [3] = span[3],
            [4] = span[4],
            [5] = span[5],
            [6] = span[6],
            [7] = span[7],
            [8] = span[8],
            [9] = span[9],
            [10] = span[10],
            [11] = span[11],
            [12] = span[12],
            [13] = span[13],
            [14] = span[14],
            [15] = span[15],
        };

        return array;

        static void ThrowArgumentException()
        {
            throw new ArgumentException("Span must have length 16.", nameof(span));
        }
    }
}
