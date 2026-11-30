using System;
using System.Runtime.InteropServices;
using AOT;

namespace UMX3rdParty.UMXlibiglDLL
{
	public class LibiglDebugDLL
	{
		private enum Color
		{
			red = 0,
			green = 1,
			blue = 2,
			black = 3,
			white = 4,
			yellow = 5,
			orange = 6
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
}
