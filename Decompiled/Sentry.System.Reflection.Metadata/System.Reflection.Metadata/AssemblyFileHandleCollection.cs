using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct AssemblyFileHandleCollection : IReadOnlyCollection<AssemblyFileHandle>, IEnumerable<AssemblyFileHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<AssemblyFileHandle>, IEnumerator, IDisposable
	{
		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public AssemblyFileHandle Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(int lastRowId)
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

	private readonly int _lastRowId = 0;

	public int Count => 0;

	internal AssemblyFileHandleCollection(int lastRowId)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<AssemblyFileHandle> IEnumerable<AssemblyFileHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
