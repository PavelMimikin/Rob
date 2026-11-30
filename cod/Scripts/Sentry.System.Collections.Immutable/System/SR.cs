using System.Resources;
using System.Runtime.CompilerServices;

namespace System
{
	internal static class SR
	{
		private static readonly bool s_usingResourceKeys;

		private static ResourceManager s_resourceManager;

		internal static ResourceManager ResourceManager
		{
			get
			{
				return null;
			}
		}

		internal static string Arg_KeyNotFoundWithKey
		{
			get
			{
				return null;
			}
		}

		internal static string ArrayInitializedStateNotEqual
		{
			get
			{
				return null;
			}
		}

		internal static string ArrayLengthsNotEqual
		{
			get
			{
				return null;
			}
		}

		internal static string CannotFindOldValue
		{
			get
			{
				return null;
			}
		}

		internal static string CapacityMustBeGreaterThanOrEqualToCount
		{
			get
			{
				return null;
			}
		}

		internal static string CapacityMustEqualCountOnMove
		{
			get
			{
				return null;
			}
		}

		internal static string CollectionModifiedDuringEnumeration
		{
			get
			{
				return null;
			}
		}

		internal static string DuplicateKey
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidEmptyOperation
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidOperationOnDefaultArray
		{
			get
			{
				return null;
			}
		}

		private static bool UsingResourceKeys()
		{
			return false;
		}

		[NullableContext(1)]
		internal static string GetResourceString(string resourceKey, [Nullable(2)] string defaultString = null)
		{
			return null;
		}

		[NullableContext(1)]
		internal static string Format(string resourceFormat, [Nullable(2)] object p1)
		{
			return null;
		}

		[NullableContext(1)]
		internal static string Format(string resourceFormat, [Nullable(2)] object p1, [Nullable(2)] object p2)
		{
			return null;
		}

		[NullableContext(2)]
		internal static string Format([Nullable(1)] string resourceFormat, object p1, object p2, object p3)
		{
			return null;
		}

		[NullableContext(1)]
		internal static string Format(string resourceFormat, [Nullable(2)] params object[] args)
		{
			return null;
		}

		[NullableContext(1)]
		internal static string Format([Nullable(2)] IFormatProvider provider, string resourceFormat, [Nullable(2)] object p1)
		{
			return null;
		}

		[NullableContext(2)]
		internal static string Format(IFormatProvider provider, [Nullable(1)] string resourceFormat, object p1, object p2)
		{
			return null;
		}

		[NullableContext(2)]
		internal static string Format(IFormatProvider provider, [Nullable(1)] string resourceFormat, object p1, object p2, object p3)
		{
			return null;
		}

		[NullableContext(1)]
		internal static string Format([Nullable(2)] IFormatProvider provider, string resourceFormat, [Nullable(2)] params object[] args)
		{
			return null;
		}
	}
}
