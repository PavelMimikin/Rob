using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Sentry.Unity
{
	public class SentryUnityInfo : ISentryUnityInfo
	{
		private Il2CppMethods _il2CppMethods;

		public bool IL2CPP
		{
			get
			{
				return false;
			}
		}

		public Il2CppMethods Il2CppMethods
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		private static string SanitizeDebugId(IntPtr debugIdPtr)
		{
			return null;
		}

		private static IntPtr Il2CppGcHandleGetTargetShim(IntPtr gchandle)
		{
			return (IntPtr)0;
		}

		[PreserveSig]
		private static extern IntPtr il2cpp_gchandle_get_target(IntPtr gchandle);

		[PreserveSig]
		private static extern void il2cpp_free(IntPtr ptr);

		[System.Runtime.CompilerServices.NullableContext(2)]
		private static void Il2CppNativeStackTraceShim(IntPtr exc, out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName)
		{
			addresses = default(IntPtr);
			numFrames = default(int);
			imageUUID = null;
			imageName = null;
		}

		[PreserveSig]
		private static extern void il2cpp_native_stack_trace(IntPtr exc, out IntPtr addresses, out int numFrames, out IntPtr imageUUID, out IntPtr imageName);
	}
}
