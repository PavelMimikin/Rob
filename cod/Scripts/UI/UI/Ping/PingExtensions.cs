using System.Runtime.CompilerServices;
using System.Text;

namespace UI.Ping
{
	public static class PingExtensions
	{
		private static readonly StringBuilder _stringBuilder;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Ping AsPing(this int amount)
		{
			return default(Ping);
		}

		public static string ToColoredString(this Ping ping, PingViewDescriptions pingViewDescriptions)
		{
			return null;
		}
	}
}
