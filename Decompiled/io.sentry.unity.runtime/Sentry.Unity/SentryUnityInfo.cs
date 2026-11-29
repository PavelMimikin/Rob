using System;
using System.Runtime.InteropServices;

namespace Sentry.Unity;

public class SentryUnityInfo : ISentryUnityInfo
{
	private Il2CppMethods _il2CppMethods;

	public bool IL2CPP => false;

	public Il2CppMethods Il2CppMethods => null;

	private static string? SanitizeDebugId(IntPtr debugIdPtr)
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

	private static void Il2CppNativeStackTraceShim(IntPtr exc, out IntPtr addresses, out int numFrames, out string? imageUUID, out string? imageName)
	{
		addresses = default;
		numFrames = default;
		imageUUID = null;
		imageName = null;
	}

	[PreserveSig]
	private static extern void il2cpp_native_stack_trace(IntPtr exc, out IntPtr addresses, out int numFrames, out IntPtr imageUUID, out IntPtr imageName);
}
