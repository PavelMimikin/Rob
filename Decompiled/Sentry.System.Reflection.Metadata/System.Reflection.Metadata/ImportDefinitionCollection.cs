using System.Collections;
using System.Collections.Generic;
using System.Reflection.Internal;

namespace System.Reflection.Metadata;

internal readonly struct ImportDefinitionCollection : IEnumerable<ImportDefinition>, IEnumerable
{
	public struct Enumerator : IEnumerator<ImportDefinition>, IEnumerator, IDisposable
	{
		private BlobReader _reader = default;

		private ImportDefinition _current = default;

		public ImportDefinition Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MemoryBlock block)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		void IDisposable.Dispose()
		{
		}
	}

	private readonly MemoryBlock _block = default;

	internal ImportDefinitionCollection(MemoryBlock block)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<ImportDefinition> IEnumerable<ImportDefinition>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
