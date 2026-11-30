using System.Collections;
using System.Collections.Generic;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ImportDefinitionCollection : IEnumerable<ImportDefinition>, IEnumerable
	{
		public struct Enumerator : IEnumerator<ImportDefinition>, IEnumerator, IDisposable
		{
			private System.Reflection.Metadata.BlobReader _reader;

			private ImportDefinition _current;

			public ImportDefinition Current
			{
				get
				{
					return default(ImportDefinition);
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

			internal Enumerator(System.Reflection.Internal.MemoryBlock block)
			{
				_reader = default(System.Reflection.Metadata.BlobReader);
				_current = default(ImportDefinition);
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			void IDisposable.Dispose()
			{
			}
		}

		private readonly System.Reflection.Internal.MemoryBlock _block;

		internal ImportDefinitionCollection(System.Reflection.Internal.MemoryBlock block)
		{
			_block = default(System.Reflection.Internal.MemoryBlock);
		}

		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		IEnumerator<ImportDefinition> IEnumerable<ImportDefinition>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
