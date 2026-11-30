using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class StringBuilderExtentions
	{
		public static StringBuilder AppendDemystified(this StringBuilder builder, Exception exception)
		{
			return null;
		}

		private static void AppendInnerException(this StringBuilder builder, Exception exception)
		{
		}
	}
}
