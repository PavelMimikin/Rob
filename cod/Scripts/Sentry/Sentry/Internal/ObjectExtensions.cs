using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ObjectExtensions
	{
		[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
		[CompilerGenerated]
		private static readonly ConditionalWeakTable<object, Dictionary<string, object>> _003CMap_003Ek__BackingField;

		[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
		private static ConditionalWeakTable<object, Dictionary<string, object>> Map
		{
			[CompilerGenerated]
			get
			{
				return _003CMap_003Ek__BackingField;
			}
		}

		private static Dictionary<string, object> AssociatedProperties(this object source)
		{
			return null;
		}

		public static void SetFused(this object source, string propertyName, [Nullable(2)] object value)
		{
		}

		public static void SetFused<T>(this object source, T value)
		{
		}

		[NullableContext(2)]
		public static T GetFused<T>([Nullable(1)] this object source, string propertyName = null)
		{
			return default(T);
		}
	}
}
