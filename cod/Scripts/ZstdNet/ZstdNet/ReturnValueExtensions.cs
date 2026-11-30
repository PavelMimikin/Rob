using System;

namespace ZstdNet
{
	internal static class ReturnValueExtensions
	{
		public static UIntPtr EnsureZdictSuccess(this UIntPtr returnValue)
		{
			return (UIntPtr)0u;
		}

		public static UIntPtr EnsureZstdSuccess(this UIntPtr returnValue)
		{
			return (UIntPtr)0u;
		}

		private static void ThrowException(UIntPtr returnValue, string message)
		{
		}

		public static IntPtr EnsureZstdSuccess(this IntPtr returnValue)
		{
			return (IntPtr)0;
		}
	}
}
