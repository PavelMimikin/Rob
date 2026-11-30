using System.Runtime.CompilerServices;

namespace System
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class HashCode
	{
		public static int Combine<T1, T2>(T1 value1, T2 value2)
		{
			return 0;
		}

		public static int Combine<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
		{
			return 0;
		}
	}
}
