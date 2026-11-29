using System.ComponentModel;
using System.Reflection;

namespace Sentry.Reflection;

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
