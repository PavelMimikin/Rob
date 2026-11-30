using System.Runtime.CompilerServices;

namespace Ben.Demystifier
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Constants
	{
		internal const string TrimWarning = "This class should be avoided when compiling for AOT.";

		internal const string SuppressionResurfaced = "Surfaced by parent class";

		internal const string AvoidAtRuntime = "Non-trimmable code is avoided at runtime";

		internal const string SingleFileFallback = "Fallback functionality for single files";
	}
}
