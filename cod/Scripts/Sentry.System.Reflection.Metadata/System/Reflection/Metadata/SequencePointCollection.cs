using System.Collections;
using System.Collections.Generic;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct SequencePointCollection : IEnumerable<System.Reflection.Metadata.SequencePoint>, IEnumerable
	{
		public struct Enumerator : IEnumerator<System.Reflection.Metadata.SequencePoint>, IEnumerator, IDisposable
		{
			private System.Reflection.Metadata.BlobReader _reader;

			private System.Reflection.Metadata.SequencePoint _current;

			private int _previousNonHiddenStartLine;

			private ushort _previousNonHiddenStartColumn;

			public System.Reflection.Metadata.SequencePoint Current
			{
				get
				{
					return default(System.Reflection.Metadata.SequencePoint);
				}
			}

			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal Enumerator(System.Reflection.Internal.MemoryBlock block, System.Reflection.Metadata.DocumentHandle document)
			{
				_reader = default(System.Reflection.Metadata.BlobReader);
				_current = default(System.Reflection.Metadata.SequencePoint);
				_previousNonHiddenStartLine = 0;
				_previousNonHiddenStartColumn = 0;
			}

			public bool MoveNext()
			{
				return false;
			}

			private void ReadDeltaLinesAndColumns(out int deltaLines, out int deltaColumns)
			{
				deltaLines = default(int);
				deltaColumns = default(int);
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

			private System.Reflection.Metadata.DocumentHandle ReadDocumentHandle()
			{
				return default(System.Reflection.Metadata.DocumentHandle);
			}

			public void Reset()
			{
			}

			void IDisposable.Dispose()
			{
			}
		}

		private readonly System.Reflection.Internal.MemoryBlock _block;

		private readonly System.Reflection.Metadata.DocumentHandle _document;

		internal SequencePointCollection(System.Reflection.Internal.MemoryBlock block, System.Reflection.Metadata.DocumentHandle document)
		{
			_block = default(System.Reflection.Internal.MemoryBlock);
			_document = default(System.Reflection.Metadata.DocumentHandle);
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<System.Reflection.Metadata.SequencePoint> IEnumerable<System.Reflection.Metadata.SequencePoint>.GetEnumerator()
		{
			return null;
		}
	}
}
