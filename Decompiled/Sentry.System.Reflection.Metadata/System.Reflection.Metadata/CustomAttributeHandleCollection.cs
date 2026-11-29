using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct CustomAttributeHandleCollection : IReadOnlyCollection<CustomAttributeHandle>, IEnumerable<CustomAttributeHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<CustomAttributeHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public CustomAttributeHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MetadataReader reader, int firstRowId, int lastRowId)
		{
		}

		private CustomAttributeHandle GetCurrentCustomAttributeIndirect()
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

	internal CustomAttributeHandleCollection(MetadataReader reader)
	{
	}

	internal CustomAttributeHandleCollection(MetadataReader reader, EntityHandle handle)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<CustomAttributeHandle> IEnumerable<CustomAttributeHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
