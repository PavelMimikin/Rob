using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodImplementationHandleCollection : IReadOnlyCollection<MethodImplementationHandle>, IEnumerable<MethodImplementationHandle>, IEnumerable
	{
		public struct Enumerator : IEnumerator<MethodImplementationHandle>, IEnumerator, IDisposable
		{
			private readonly int _lastRowId;

			private int _currentRowId;

			private const int EnumEnded = 16777216;

			public MethodImplementationHandle Current
			{
				get
				{
					return default(MethodImplementationHandle);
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

		private readonly int _lastRowId;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		[NullableContext(1)]
		internal MethodImplementationHandleCollection(System.Reflection.Metadata.MetadataReader reader, TypeDefinitionHandle containingType)
		{
			_firstRowId = 0;
			_lastRowId = 0;
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<MethodImplementationHandle> IEnumerable<MethodImplementationHandle>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
