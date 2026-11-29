using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct EventDefinitionHandleCollection : IReadOnlyCollection<EventDefinitionHandle>, IEnumerable<EventDefinitionHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<EventDefinitionHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public EventDefinitionHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MetadataReader reader, int firstRowId, int lastRowId)
		{
		}

		private EventDefinitionHandle GetCurrentEventIndirect()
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

	internal EventDefinitionHandleCollection(MetadataReader reader)
	{
	}

	internal EventDefinitionHandleCollection(MetadataReader reader, TypeDefinitionHandle containingType)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<EventDefinitionHandle> IEnumerable<EventDefinitionHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
