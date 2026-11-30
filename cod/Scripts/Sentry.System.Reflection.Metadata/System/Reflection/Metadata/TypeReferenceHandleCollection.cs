using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeReferenceHandleCollection : IReadOnlyCollection<TypeReferenceHandle>, IEnumerable<TypeReferenceHandle>, IEnumerable
	{
		public struct Enumerator : IEnumerator<TypeReferenceHandle>, IEnumerator, IDisposable
		{
			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public TypeReferenceHandle Current
			{
				get
				{
					return default(TypeReferenceHandle);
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

			internal Enumerator(int lastRowId)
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

		private readonly int _lastRowId;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		internal TypeReferenceHandleCollection(int lastRowId)
		{
			_lastRowId = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<TypeReferenceHandle> IEnumerable<TypeReferenceHandle>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
