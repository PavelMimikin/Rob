using System.Text;
using UnityEngine.Pool;

namespace UnityEngine.Localization
{
	internal static class StringBuilderPool
	{
		internal static readonly ObjectPool<StringBuilder> s_Pool;

		public static StringBuilder Get()
		{
			return null;
		}

		public static PooledObject<StringBuilder> Get(out StringBuilder value)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			value = null;
			return default(PooledObject<StringBuilder>);
		}

		public static void Release(StringBuilder toRelease)
		{
		}
	}
}
