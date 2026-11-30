using System;

namespace Sentry.Unity
{
	public delegate void Il2CppNativeStackTrace(IntPtr exc, out IntPtr addresses, out int numFrames, out string imageUUID, out string imageName);
}
