using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	internal static class EnumExtensions
	{
		public static T ParseEnum<T>([Nullable(1)] this string str) where T : struct, Enum
		{
			return default(T);
		}
	}
}
