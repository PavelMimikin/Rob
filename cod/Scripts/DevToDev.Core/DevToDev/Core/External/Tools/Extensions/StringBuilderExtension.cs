using System.Text;

namespace DevToDev.Core.External.Tools.Extensions
{
	internal static class StringBuilderExtension
	{
		public static void AppendIfNotNullOrEmpty(this StringBuilder stringBuilder, string checking, string append)
		{
		}

		public static void AppendIfNotDefault(this StringBuilder stringBuilder, long checking, string append)
		{
		}

		public static void AppendIfNotDefault(this StringBuilder stringBuilder, double checking, string append)
		{
		}

		public static void AppendIfNotNull<T>(this StringBuilder stringBuilder, T? checking, string append) where T : struct
		{
		}
	}
}
