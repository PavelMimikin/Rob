using System.Collections;
using System.Collections.Generic;
using System.Reflection.Internal;

namespace System.Reflection.Metadata;

internal readonly struct SequencePointCollection : IEnumerable<SequencePoint>, IEnumerable
{
	public struct Enumerator : IEnumerator<SequencePoint>, IEnumerator, IDisposable
	{
		private BlobReader _reader = default;

		private SequencePoint _current = default;

		private int _previousNonHiddenStartLine = 0;

		private ushort _previousNonHiddenStartColumn = 0;

		public SequencePoint Current => default;

		object IEnumerator.Current => null;

		internal Enumerator(MemoryBlock block, DocumentHandle document)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private void ReadDeltaLinesAndColumns(out int deltaLines, out int deltaColumns)
		{
			deltaLines = default;
			deltaColumns = default;
		}

		private int ReadLine()
		{
			return 0;
		}

		private ushort ReadColumn()
		{
			return 0;
		}

		private int AddOffsets(int value, int delta)
		{
			return 0;
		}

		private int AddLines(int value, int delta)
		{
			return 0;
		}

		private ushort AddColumns(ushort value, int delta)
		{
			return 0;
		}

		private DocumentHandle ReadDocumentHandle()
		{
			return default;
		}

		public void Reset()
		{
		}

		void IDisposable.Dispose()
		{
		}
	}

	private readonly MemoryBlock _block = default;

	private readonly DocumentHandle _document = default;

	internal SequencePointCollection(MemoryBlock block, DocumentHandle document)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	IEnumerator<SequencePoint> IEnumerable<SequencePoint>.GetEnumerator()
	{
		return null;
	}
}
