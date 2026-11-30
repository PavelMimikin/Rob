using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sentry
{
	internal static class AttributeReader
	{
		[NullableContext(1)]
		public static string TryGetProjectDirectory(Assembly assembly)
		{
			return null;
		}
	}
}
