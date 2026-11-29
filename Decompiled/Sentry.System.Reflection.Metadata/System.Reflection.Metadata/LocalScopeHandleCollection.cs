using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct LocalScopeHandleCollection : IReadOnlyCollection<LocalScopeHandle>, IEnumerable<LocalScopeHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<LocalScopeHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public LocalScopeHandle Current => default;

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

	public struct ChildrenEnumerator : IEnumerator<LocalScopeHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _parentEndOffset = 0;

		private readonly int _parentRowId = 0;

		private readonly MethodDefinitionHandle _parentMethodRowId = default;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public LocalScopeHandle Current => default;

		object IEnumerator.Current => null;

		internal ChildrenEnumerator(MetadataReader reader, int parentRowId)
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

	internal LocalScopeHandleCollection(MetadataReader reader, int methodDefinitionRowId)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<LocalScopeHandle> IEnumerable<LocalScopeHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
