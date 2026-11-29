using System;
using System.Collections;
using System.Collections.Generic;

namespace Framework.Replication.Enum;

public struct EnumEnumerator<T>(IEnum<T> @enum) : IEnumerator<T>, IEnumerator, IDisposable where T : notnull
{
	private readonly IEnum<T> _enum = null;

	private readonly int _count = 0;

	private int _index = 0;

	public T Current { get; private set; } = default;

	object? IEnumerator.Current => null;

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
	}
}
