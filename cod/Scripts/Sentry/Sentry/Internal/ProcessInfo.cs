using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ProcessInfo
	{
		[Nullable(2)]
		internal static ProcessInfo Instance;

		[CompilerGenerated]
		private readonly DateTimeOffset? _003CBootTime_003Ek__BackingField;

		private Task _preciseAppStartupTask;

		private int? _id;

		internal DateTimeOffset? StartupTime { get; private set; }

		internal DateTimeOffset? BootTime
		{
			[CompilerGenerated]
			get
			{
				return _003CBootTime_003Ek__BackingField;
			}
		}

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

		internal ProcessInfo(SentryOptions options, [Nullable(2)] Func<DateTimeOffset> findPreciseStartupTime = null)
		{
		}

		private static DateTimeOffset GetStartupTime()
		{
			return default(DateTimeOffset);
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
}
