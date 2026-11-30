using UnityEngine.Localization.SmartFormat.Core.Output;
using UnityEngine.Pool;

namespace UnityEngine.Localization.SmartFormat
{
	internal static class StringOutputPool
	{
		internal static readonly ObjectPool<StringOutput> s_Pool;

		public static StringOutput Get(int capacity)
		{
			return null;
		}

		public static PooledObject<StringOutput> Get(int capacity, out StringOutput value)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			value = null;
			return default(PooledObject<StringOutput>);
		}

		public static void Release(StringOutput toRelease)
		{
		}
	}
}
