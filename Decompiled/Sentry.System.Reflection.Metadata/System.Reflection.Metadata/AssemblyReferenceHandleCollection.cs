using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct AssemblyReferenceHandleCollection : IReadOnlyCollection<AssemblyReferenceHandle>, IEnumerable<AssemblyReferenceHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<AssemblyReferenceHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		private int _virtualRowId = 0;

		public AssemblyReferenceHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MetadataReader reader)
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

	public int Count => 0;

	internal AssemblyReferenceHandleCollection(MetadataReader reader)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<AssemblyReferenceHandle> IEnumerable<AssemblyReferenceHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
