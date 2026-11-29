using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct DocumentHandleCollection : IReadOnlyCollection<DocumentHandle>, IEnumerable<DocumentHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<DocumentHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public DocumentHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MetadataReader reader, int firstRowId, int lastRowId)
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

	private readonly MetadataReader _reader = null;

	private readonly int _firstRowId = 0;

	private readonly int _lastRowId = 0;

	public int Count => 0;

	internal DocumentHandleCollection(MetadataReader reader)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<DocumentHandle> IEnumerable<DocumentHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
