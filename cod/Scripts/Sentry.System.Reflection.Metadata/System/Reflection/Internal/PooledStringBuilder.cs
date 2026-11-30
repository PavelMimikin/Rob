using System.Runtime.CompilerServices;
using System.Text;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class PooledStringBuilder
	{
		public readonly StringBuilder Builder;

		private readonly System.Reflection.Internal.ObjectPool<System.Reflection.Internal.PooledStringBuilder> _pool;

		private static readonly System.Reflection.Internal.ObjectPool<System.Reflection.Internal.PooledStringBuilder> s_poolInstance;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		private PooledStringBuilder(System.Reflection.Internal.ObjectPool<System.Reflection.Internal.PooledStringBuilder> pool)
		{
		}

		public void Free()
		{
		}

		public string ToStringAndFree()
		{
			return null;
		}

		public static System.Reflection.Internal.ObjectPool<System.Reflection.Internal.PooledStringBuilder> CreatePool()
		{
			return null;
		}

		public static System.Reflection.Internal.PooledStringBuilder GetInstance()
		{
			return null;
		}
	}
}
