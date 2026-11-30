using System;
using System.Runtime.InteropServices;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.Platform;

namespace Epic.OnlineServices
{
	public static class WindowsBindings
	{
		[PreserveSig]
		internal static extern Result EOS_IntegratedPlatformOptionsContainer_Add_WindowsSteam(IntPtr handle, ref WindowsSteamIntegratedPlatformOptionsContainerAddOptionsInternal inOptions);

		[PreserveSig]
		internal static extern IntPtr EOS_Platform_Create_Windows(ref WindowsOptionsInternal options);
	}
}
