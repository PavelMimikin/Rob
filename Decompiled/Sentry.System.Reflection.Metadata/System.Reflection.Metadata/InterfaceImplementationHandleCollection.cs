using System.Collections;
using System.Collections.Generic;

namespace System.Reflection.Metadata;

internal readonly struct InterfaceImplementationHandleCollection : IReadOnlyCollection<InterfaceImplementationHandle>, IEnumerable<InterfaceImplementationHandle>, IEnumerable
{
	public struct Enumerator : IEnumerator<InterfaceImplementationHandle>, IEnumerator, IDisposable
	{
		private readonly MetadataReader _reader = null;

		private readonly int _lastRowId = 0;

		private int _currentRowId = 0;

		private const int EnumEnded = 16777216;

		public InterfaceImplementationHandle Current => default;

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

	internal InterfaceImplementationHandleCollection(MetadataReader reader, TypeDefinitionHandle implementingType)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<InterfaceImplementationHandle> IEnumerable<InterfaceImplementationHandle>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
