using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct ParameterHandleCollection : IReadOnlyCollection<ParameterHandle>, IEnumerable<ParameterHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<ParameterHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public ParameterHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MetadataReader reader, int firstRowId, int lastRowId)
		{
		}

		private ParameterHandle GetCurrentParameterIndirect()
		{
			return default;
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

	private readonly MetadataReader _reader = null;

	private readonly int _firstRowId = 0;

	private readonly int _lastRowId = 0;

	public int Count => 0;

	internal ParameterHandleCollection(MetadataReader reader, MethodDefinitionHandle containingMethod)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<ParameterHandle> IEnumerable<ParameterHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
