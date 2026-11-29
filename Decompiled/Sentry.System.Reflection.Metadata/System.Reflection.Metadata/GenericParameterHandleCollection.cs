using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct GenericParameterHandleCollection : IReadOnlyList<GenericParameterHandle>, IEnumerable<GenericParameterHandle>, IEnumerable, IReadOnlyCollection<GenericParameterHandle>
{
	public struct Enumerator : IEnumerator<GenericParameterHandle>, IEnumerator, IDisposable
	{
		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public GenericParameterHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(int firstRowId, int lastRowId)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		void IDisposable.Dispose()
		{
		}
	}

	private readonly int _firstRowId = 0;

	private readonly ushort _count = 0;

	public int Count => 0;

	public GenericParameterHandle this[int index] => default;

	internal GenericParameterHandleCollection(int firstRowId, ushort count)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<GenericParameterHandle> IEnumerable<GenericParameterHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
