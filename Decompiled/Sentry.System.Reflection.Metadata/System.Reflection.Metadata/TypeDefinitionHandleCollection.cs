using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct TypeDefinitionHandleCollection : IReadOnlyCollection<TypeDefinitionHandle>, IEnumerable<TypeDefinitionHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<TypeDefinitionHandle>, IEnumerator, IDisposable
	{
		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public TypeDefinitionHandle Current => default;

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

	internal TypeDefinitionHandleCollection(int lastRowId)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<TypeDefinitionHandle> IEnumerable<TypeDefinitionHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
