using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ParameterHandleCollection : IReadOnlyCollection<ParameterHandle>, IEnumerable<ParameterHandle>, IEnumerable
	{
		public struct Enumerator : IEnumerator<ParameterHandle>, IEnumerator, IDisposable
		{
			private readonly System.Reflection.Metadata.MetadataReader _reader;

			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public ParameterHandle Current
			{
				get
				{
					return default(ParameterHandle);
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

			private ParameterHandle GetCurrentParameterIndirect()
			{
				return default(ParameterHandle);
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
		internal ParameterHandleCollection(System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.MethodDefinitionHandle containingMethod)
		{
			_reader = null;
			_firstRowId = 0;
			_lastRowId = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<ParameterHandle> IEnumerable<ParameterHandle>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
