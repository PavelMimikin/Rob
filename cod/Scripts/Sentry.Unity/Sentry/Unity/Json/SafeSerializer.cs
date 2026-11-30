using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Unity.Json
{
	internal static class SafeSerializer
	{
		[NullableContext(2)]
		public static string SerializeSafely([Nullable(1)] object value, IDiagnosticLogger logger = null)
		{
			return null;
		}
	}
}
