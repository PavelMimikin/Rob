using System.Text;

namespace System.Reflection.Internal;

internal class PooledStringBuilder
{
	public readonly StringBuilder Builder;

	private readonly ObjectPool<PooledStringBuilder> _pool;

	private static readonly ObjectPool<PooledStringBuilder> s_poolInstance;

	public int Length => 0;

	private PooledStringBuilder(ObjectPool<PooledStringBuilder> pool)
	{
	}

	public void Free()
	{
	}

	public string ToStringAndFree()
	{
		return null;
	}

	public static ObjectPool<PooledStringBuilder> CreatePool()
	{
		return null;
	}

	public static PooledStringBuilder GetInstance()
	{
		return null;
	}
}
