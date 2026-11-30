using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Helpers.Internals
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class RefEnumerableHelper
	{
		public static void Clear<T>(ref T r0, [System.Runtime.CompilerServices.NativeInteger] IntPtr length, [System.Runtime.CompilerServices.NativeInteger] IntPtr step)
		{
		}

		public static void CopyTo<T>(ref T sourceRef, ref T destinationRef, [System.Runtime.CompilerServices.NativeInteger] IntPtr length, [System.Runtime.CompilerServices.NativeInteger] IntPtr sourceStep)
		{
		}

		public static void CopyTo<T>(ref T sourceRef, ref T destinationRef, [System.Runtime.CompilerServices.NativeInteger] IntPtr length, [System.Runtime.CompilerServices.NativeInteger] IntPtr sourceStep, [System.Runtime.CompilerServices.NativeInteger] IntPtr destinationStep)
		{
		}

		public static void CopyFrom<T>(ref T sourceRef, ref T destinationRef, [System.Runtime.CompilerServices.NativeInteger] IntPtr length, [System.Runtime.CompilerServices.NativeInteger] IntPtr sourceStep)
		{
		}

		public static void Fill<T>(ref T r0, [System.Runtime.CompilerServices.NativeInteger] IntPtr length, [System.Runtime.CompilerServices.NativeInteger] IntPtr step, T value)
		{
		}
	}
}
