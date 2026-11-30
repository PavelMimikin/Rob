using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ExceptionUtilities
	{
		internal static Exception Unreachable
		{
			get
			{
				return null;
			}
		}

		internal static Exception UnexpectedValue(object value)
		{
			return null;
		}
	}
}
