using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct CustomDebugInformationHandleCollection : IReadOnlyCollection<CustomDebugInformationHandle>, IEnumerable<CustomDebugInformationHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<CustomDebugInformationHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public CustomDebugInformationHandle Current => default;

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

	internal CustomDebugInformationHandleCollection(MetadataReader reader)
	{
	}

	internal CustomDebugInformationHandleCollection(MetadataReader reader, EntityHandle handle)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<CustomDebugInformationHandle> IEnumerable<CustomDebugInformationHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
