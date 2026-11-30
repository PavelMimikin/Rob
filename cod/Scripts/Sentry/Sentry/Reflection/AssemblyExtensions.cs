using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sentry.Reflection
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class AssemblyExtensions
	{
		public static SdkVersion GetNameAndVersion(this Assembly asm)
		{
			return null;
		}

		internal static string GetVersion(this Assembly assembly)
		{
			return null;
		}
	}
}
