using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections
{
	internal static class ThrowHelper
	{
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowKeyNotFound<TKey>(TKey key)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowDuplicateKey<TKey>(TKey key)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowConcurrentOperation()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowIndexArgumentOutOfRange()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowVersionCheckFailed()
		{
		}

		public static void ThrowIfNegative(int value, [CallerArgumentExpression("value")] string paramName = null)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private static void ThrowNegative(int value, string paramName)
		{
		}
	}
}
