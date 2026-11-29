using System;

namespace Sentry.Unity;

internal class NativeStackTrace
{
	public IntPtr[] Frames { get; set; }

	public string? ImageUuid { get; set; }

	public string? ImageName { get; set; }
}
