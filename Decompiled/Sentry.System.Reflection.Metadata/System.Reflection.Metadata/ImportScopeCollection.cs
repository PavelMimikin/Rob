using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct ImportScopeCollection : IReadOnlyCollection<ImportScopeHandle>, IEnumerable<ImportScopeHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<ImportScopeHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public ImportScopeHandle Current => default;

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

	internal ImportScopeCollection(MetadataReader reader)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<ImportScopeHandle> IEnumerable<ImportScopeHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
