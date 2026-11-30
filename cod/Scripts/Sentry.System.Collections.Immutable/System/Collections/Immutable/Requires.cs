using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(2)]
	[Nullable(0)]
	internal static class Requires
	{
		[NullableContext(1)]
		[DebuggerStepThrough]
		public static void NotNull<T>([ValidatedNotNull] T value, [Nullable(2)] string parameterName) where T : class
		{
		}

		[NullableContext(1)]
		[DebuggerStepThrough]
		public static T NotNullPassthrough<T>([ValidatedNotNull] T value, [Nullable(2)] string parameterName) where T : class
		{
			return null;
		}

		[DebuggerStepThrough]
		public static void NotNullAllowStructs<T>([Nullable(1)][ValidatedNotNull] T value, string parameterName)
		{
		}

		[DebuggerStepThrough]
		private static void FailArgumentNullException(string parameterName)
		{
		}

		[DebuggerStepThrough]
		public static void Range(bool condition, string parameterName, string message = null)
		{
		}

		[DebuggerStepThrough]
		public static void FailRange(string parameterName, string message = null)
		{
		}

		[DebuggerStepThrough]
		public static void Argument(bool condition, string parameterName, string message)
		{
		}

		[DebuggerStepThrough]
		public static void Argument(bool condition)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[NullableContext(1)]
		[DebuggerStepThrough]
		public static void FailObjectDisposed<TDisposed>(TDisposed disposed)
		{
		}
	}
}
