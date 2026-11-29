using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct TypeReferenceHandleCollection : IReadOnlyCollection<TypeReferenceHandle>, IEnumerable<TypeReferenceHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<TypeReferenceHandle>, IEnumerator, IDisposable
	{
		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public TypeReferenceHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(int lastRowId)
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

	private readonly int _lastRowId = 0;

	public int Count => 0;

	internal TypeReferenceHandleCollection(int lastRowId)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<TypeReferenceHandle> IEnumerable<TypeReferenceHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
