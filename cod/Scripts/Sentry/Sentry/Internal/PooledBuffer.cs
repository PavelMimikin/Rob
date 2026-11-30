using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct PooledBuffer<T> : IDisposable
	{
		[CompilerGenerated]
		private readonly T[] _003CArray_003Ek__BackingField;

		public T[] Array
		{
			[CompilerGenerated]
			get
			{
				return _003CArray_003Ek__BackingField;
			}
		}

		public PooledBuffer(int minimumLength)
		{
			_003CArray_003Ek__BackingField = null;
		}

		public void Dispose()
		{
		}
	}
}
