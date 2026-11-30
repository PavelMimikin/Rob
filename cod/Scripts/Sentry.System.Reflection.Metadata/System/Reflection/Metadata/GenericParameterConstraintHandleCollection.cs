using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GenericParameterConstraintHandleCollection : IReadOnlyList<GenericParameterConstraintHandle>, IEnumerable<GenericParameterConstraintHandle>, IEnumerable, IReadOnlyCollection<GenericParameterConstraintHandle>
	{
		public struct Enumerator : IEnumerator<GenericParameterConstraintHandle>, IEnumerator, IDisposable
		{
			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public GenericParameterConstraintHandle Current
			{
				get
				{
					return default(GenericParameterConstraintHandle);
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

		public GenericParameterConstraintHandle this[int index]
		{
			get
			{
				return default(GenericParameterConstraintHandle);
			}
		}

		internal GenericParameterConstraintHandleCollection(int firstRowId, ushort count)
		{
			_firstRowId = 0;
			_count = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<GenericParameterConstraintHandle> IEnumerable<GenericParameterConstraintHandle>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
