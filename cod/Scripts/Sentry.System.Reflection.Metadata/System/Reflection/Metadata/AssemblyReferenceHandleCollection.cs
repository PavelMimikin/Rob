using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct AssemblyReferenceHandleCollection : IReadOnlyCollection<AssemblyReferenceHandle>, IEnumerable<AssemblyReferenceHandle>, IEnumerable
	{
		public struct Enumerator : IEnumerator<AssemblyReferenceHandle>, IEnumerator, IDisposable
		{
			private readonly System.Reflection.Metadata.MetadataReader _reader;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			private int _virtualRowId;

			public AssemblyReferenceHandle Current
			{
				get
				{
					return default(AssemblyReferenceHandle);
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

			[NullableContext(1)]
			internal Enumerator(System.Reflection.Metadata.MetadataReader reader)
			{
				_reader = null;
				_currentRowId = 0;
				_virtualRowId = 0;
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

		private readonly System.Reflection.Metadata.MetadataReader _reader;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		[NullableContext(1)]
		internal AssemblyReferenceHandleCollection(System.Reflection.Metadata.MetadataReader reader)
		{
			_reader = null;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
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
}
