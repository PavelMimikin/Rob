using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct CustomDebugInformationHandleCollection : IReadOnlyCollection<CustomDebugInformationHandle>, IEnumerable<CustomDebugInformationHandle>, IEnumerable
	{
		public struct Enumerator : IEnumerator<CustomDebugInformationHandle>, IEnumerator, IDisposable
		{
			private readonly System.Reflection.Metadata.MetadataReader _reader;

			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public CustomDebugInformationHandle Current
			{
				get
				{
					return default(CustomDebugInformationHandle);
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
			internal Enumerator(System.Reflection.Metadata.MetadataReader reader, int firstRowId, int lastRowId)
			{
				_reader = null;
				_lastRowId = 0;
				_currentRowId = 0;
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

		private readonly int _firstRowId;

		private readonly int _lastRowId;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		[NullableContext(1)]
		internal CustomDebugInformationHandleCollection(System.Reflection.Metadata.MetadataReader reader)
		{
			_reader = null;
			_firstRowId = 0;
			_lastRowId = 0;
		}

		[NullableContext(1)]
		internal CustomDebugInformationHandleCollection(System.Reflection.Metadata.MetadataReader reader, EntityHandle handle)
		{
			_reader = null;
			_firstRowId = 0;
			_lastRowId = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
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
}
