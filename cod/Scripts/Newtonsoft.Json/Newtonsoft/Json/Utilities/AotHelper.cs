using System;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(2)]
	[Nullable(0)]
	public static class AotHelper
	{
		private static bool s_alwaysFalse;

		[NullableContext(1)]
		public static void Ensure(Action action)
		{
		}

		public static void EnsureType<T>() where T : new()
		{
		}

		public static void EnsureList<T>()
		{
		}

		public static void EnsureDictionary<TKey, TValue>()
		{
		}

		public static bool IsFalse()
		{
			return false;
		}
	}
}
