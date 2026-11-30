using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Replication.Enum
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public struct EnumEnumerator<T> : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly IEnum<T> _enum;

		private readonly int _count;

		private int _index;

		public T Current
		{
			[IsReadOnly]
			get;
			private set; }

		[System.Runtime.CompilerServices.Nullable(2)]
		object IEnumerator.Current
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
		}

		public EnumEnumerator(IEnum<T> @enum)
		{
			_enum = null;
			_count = 0;
			_index = 0;
			Current = default(T);
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}
	}
}
