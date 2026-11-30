using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GenericParameterHandleCollection : IReadOnlyList<GenericParameterHandle>, IEnumerable<GenericParameterHandle>, IEnumerable, IReadOnlyCollection<GenericParameterHandle>
	{
		public struct Enumerator : IEnumerator<GenericParameterHandle>, IEnumerator, IDisposable
		{
			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public GenericParameterHandle Current
			{
				get
				{
					return default(GenericParameterHandle);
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

			internal Enumerator(int firstRowId, int lastRowId)
			{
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

		private readonly int _firstRowId;

		private readonly ushort _count;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public GenericParameterHandle this[int index]
		{
			get
			{
				return default(GenericParameterHandle);
			}
		}

		internal GenericParameterHandleCollection(int firstRowId, ushort count)
		{
			_firstRowId = 0;
			_count = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<GenericParameterHandle> IEnumerable<GenericParameterHandle>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
