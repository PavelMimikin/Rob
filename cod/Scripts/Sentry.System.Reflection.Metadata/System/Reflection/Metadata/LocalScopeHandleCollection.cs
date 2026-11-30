using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalScopeHandleCollection : IReadOnlyCollection<LocalScopeHandle>, IEnumerable<LocalScopeHandle>, IEnumerable
	{
		public struct Enumerator : IEnumerator<LocalScopeHandle>, IEnumerator, IDisposable
		{
			private readonly System.Reflection.Metadata.MetadataReader _reader;

			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public LocalScopeHandle Current
			{
				get
				{
					return default(LocalScopeHandle);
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

		public struct ChildrenEnumerator : IEnumerator<LocalScopeHandle>, IEnumerator, IDisposable
		{
			private readonly System.Reflection.Metadata.MetadataReader _reader;

			private readonly int _parentEndOffset;

			private readonly int _parentRowId;

			private readonly System.Reflection.Metadata.MethodDefinitionHandle _parentMethodRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public LocalScopeHandle Current
			{
				get
				{
					return default(LocalScopeHandle);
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
			internal ChildrenEnumerator(System.Reflection.Metadata.MetadataReader reader, int parentRowId)
			{
				_reader = null;
				_parentEndOffset = 0;
				_parentRowId = 0;
				_parentMethodRowId = default(System.Reflection.Metadata.MethodDefinitionHandle);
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
		internal LocalScopeHandleCollection(System.Reflection.Metadata.MetadataReader reader, int methodDefinitionRowId)
		{
			_reader = null;
			_firstRowId = 0;
			_lastRowId = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<LocalScopeHandle> IEnumerable<LocalScopeHandle>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
