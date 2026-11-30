using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal static class FnvHash
	{
		private const int Offset = -2128831035;

		private const int Prime = 16777619;

		[NullableContext(1)]
		internal static int ComputeHash(string input)
		{
			return 0;
		}
	}
}
