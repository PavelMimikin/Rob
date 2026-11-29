using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct GenericParameterConstraintHandleCollection : IReadOnlyList<GenericParameterConstraintHandle>, IEnumerable<GenericParameterConstraintHandle>, IEnumerable, IReadOnlyCollection<GenericParameterConstraintHandle>
{
	public struct Enumerator : IEnumerator<GenericParameterConstraintHandle>, IEnumerator, IDisposable
	{
		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public GenericParameterConstraintHandle Current => default;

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

	public GenericParameterConstraintHandle this[int index] => default;

	internal GenericParameterConstraintHandleCollection(int firstRowId, ushort count)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<GenericParameterConstraintHandle> IEnumerable<GenericParameterConstraintHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
