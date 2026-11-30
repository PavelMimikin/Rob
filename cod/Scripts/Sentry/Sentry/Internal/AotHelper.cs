using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class AotHelper
	{
		internal const string AvoidAtRuntime = "Non-trimmable code is avoided at runtime";

		[CompilerGenerated]
		private static readonly bool _003CIsTrimmed_003Ek__BackingField;

		internal static bool IsTrimmed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTrimmed_003Ek__BackingField;
			}
		}

		static AotHelper()
		{
		}

		[NullableContext(2)]
		[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
		internal static bool CheckIsTrimmed(IDiagnosticLogger logger = null)
		{
			return false;
		}

		private static bool TryGetBoolean(string key, out bool value)
		{
			value = default(bool);
			return false;
		}
	}
}
