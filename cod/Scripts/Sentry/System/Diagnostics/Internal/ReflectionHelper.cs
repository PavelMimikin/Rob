using System.Runtime.CompilerServices;

namespace System.Diagnostics.Internal
{
	internal static class ReflectionHelper
	{
		[NullableContext(1)]
		public static bool IsValueTuple(this Type type)
		{
			return false;
		}
	}
}
