using UnityEngine.Localization.SmartFormat.Core.Formatting;
using UnityEngine.Localization.SmartFormat.Core.Parsing;
using UnityEngine.Pool;

namespace UnityEngine.Localization.SmartFormat
{
	internal static class FormatCachePool
	{
		internal static readonly ObjectPool<FormatCache> s_Pool;

		public static FormatCache Get(Format format)
		{
			return null;
		}

		public static PooledObject<FormatCache> Get(Format format, out FormatCache value)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			value = null;
			return default(PooledObject<FormatCache>);
		}

		public static void Release(FormatCache toRelease)
		{
		}
	}
}
