using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ModuleExtensions
	{
		internal const string UnknownLocation = "<Unknown>";

		[UnconditionalSuppressMessage("SingleFile", "IL3002: calling members marked with 'RequiresAssemblyFilesAttribute'", Justification = "Non-trimmable code is avoided at runtime")]
		public static string GetNameOrScopeName(this Module module)
		{
			return null;
		}
	}
}
