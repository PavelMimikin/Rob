using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct PropertyDefinitionHandleCollection : IReadOnlyCollection<PropertyDefinitionHandle>, IEnumerable<PropertyDefinitionHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<PropertyDefinitionHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public PropertyDefinitionHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MetadataReader reader, int firstRowId, int lastRowId)
		{
		}

		private PropertyDefinitionHandle GetCurrentPropertyIndirect()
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

	internal PropertyDefinitionHandleCollection(MetadataReader reader)
	{
	}

	internal PropertyDefinitionHandleCollection(MetadataReader reader, TypeDefinitionHandle containingType)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<PropertyDefinitionHandle> IEnumerable<PropertyDefinitionHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
