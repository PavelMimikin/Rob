using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Sentry.Internal;

internal class ProcessInfo
{
	internal static ProcessInfo? Instance;

	private Task _preciseAppStartupTask;

	private int? _id;

	internal DateTimeOffset? StartupTime { get; private set; }

	internal DateTimeOffset? BootTime { get; }

	internal Task PreciseAppStartupTask
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public int? GetId(SentryOptions options)
	{
		return null;
	}

	private int? GetCurrentProcessId(SentryOptions options)
	{
		return null;
	}

	internal ProcessInfo(SentryOptions options, Func<DateTimeOffset>? findPreciseStartupTime = null)
	{
	}

	private static DateTimeOffset GetStartupTime()
	{
		return default;
	}

	public bool? ApplicationIsActivated(SentryOptions options)
	{
		return null;
	}

	[PreserveSig]
	private static extern IntPtr GetForegroundWindow();

	[PreserveSig]
	private static extern int GetWindowThreadProcessId(IntPtr handle, out int processId);
}
