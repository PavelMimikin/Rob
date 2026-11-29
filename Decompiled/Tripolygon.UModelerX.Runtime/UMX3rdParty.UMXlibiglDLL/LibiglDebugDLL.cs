using System;
using System.Runtime.InteropServices;
using AOT;

namespace UMX3rdParty.UMXlibiglDLL;

public class LibiglDebugDLL
{
	private enum Color
	{
		red,
		green,
		blue,
		black,
		white,
		yellow,
		orange
	}

	private delegate void debugCallback(IntPtr request, int color, int size);

	public static void Init()
	{
	}

	[PreserveSig]
	private static extern void RegisterDebugCallback(debugCallback cb);

	[MonoPInvokeCallback(typeof(debugCallback))]
	private static void OnDebugCallback(IntPtr request, int color, int size)
	{
	}
}
