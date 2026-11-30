using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using Sentry.Extensibility;
using Sentry.Unity.Integrations;

namespace Sentry.Unity.Native
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class SentryNativeBridge
	{
		[NullableContext(0)]
		[UnmanagedFunctionPointer(CallingConvention.Cdecl, SetLastError = true)]
		private delegate void sentry_logger_function_t(int level, IntPtr message, IntPtr argsAddress, IntPtr userData);

		[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 24)]
		[NullableContext(0)]
		private struct VaListLinux64
		{
			private uint gp_offset;

			private uint fp_offset;

			private IntPtr overflow_arg_area;

			private IntPtr reg_save_area;
		}

		private const string SentryLib = "sentry";

		[Nullable(2)]
		private static IDiagnosticLogger Logger;

		private static bool UseLibC;

		private static bool IsWindows;

		public static bool Init(SentryUnityOptions options)
		{
			return false;
		}

		public static void Close()
		{
		}

		internal static bool HandleCrashedLastRun(SentryUnityOptions options)
		{
			return false;
		}

		internal static string GetDatabasePath(SentryUnityOptions options, [Nullable(2)] IApplication application = null)
		{
			return null;
		}

		internal static void ReinstallBackend()
		{
		}

		internal static void AppHangHeartbeat()
		{
		}

		[PreserveSig]
		private static extern IntPtr sentry_options_new();

		[PreserveSig]
		private static extern void sentry_options_set_dsn(IntPtr options, string dsn);

		[PreserveSig]
		private static extern void sentry_options_set_release(IntPtr options, string release);

		[PreserveSig]
		private static extern void sentry_options_set_debug(IntPtr options, int debug);

		[PreserveSig]
		private static extern void sentry_options_set_environment(IntPtr options, string environment);

		[PreserveSig]
		private static extern void sentry_options_set_sample_rate(IntPtr options, double rate);

		[PreserveSig]
		private static extern void sentry_options_set_database_path(IntPtr options, string path);

		[PreserveSig]
		private static extern void sentry_options_set_database_pathw(IntPtr options, string path);

		[PreserveSig]
		private static extern void sentry_options_set_auto_session_tracking(IntPtr options, int debug);

		[PreserveSig]
		private static extern void sentry_options_set_attach_screenshot(IntPtr options, int attachScreenshot);

		[PreserveSig]
		private static extern void sentry_options_set_shutdown_timeout(IntPtr options, ulong shutdown_timeout);

		[PreserveSig]
		private static extern void sentry_options_set_enable_logs(IntPtr options, int enable_logs);

		[PreserveSig]
		private static extern void sentry_options_set_enable_metrics(IntPtr options, int enable_metrics);

		[PreserveSig]
		private static extern void sentry_options_set_enable_app_hang_tracking(IntPtr options, int enabled);

		[PreserveSig]
		private static extern void sentry_options_set_app_hang_timeout(IntPtr options, ulong timeout);

		[PreserveSig]
		private static extern void sentry_options_set_logger(IntPtr options, sentry_logger_function_t logger, IntPtr userData);

		[MonoPInvokeCallback(typeof(sentry_logger_function_t))]
		private static void nativeLog(int cLevel, IntPtr format, IntPtr args, IntPtr userData)
		{
		}

		private static void nativeLogImpl(int cLevel, IntPtr format, IntPtr args, IntPtr userData)
		{
		}

		[PreserveSig]
		private static extern int vsnprintf_windows(IntPtr buffer, UIntPtr bufferSize, IntPtr format, IntPtr args);

		[PreserveSig]
		private static extern int vsnprintf_linux(IntPtr buffer, UIntPtr bufferSize, IntPtr format, IntPtr args);

		private static int vsnprintf(IntPtr buffer, UIntPtr bufferSize, IntPtr format, IntPtr args)
		{
			return 0;
		}

		private static void WithAllocatedPtr(int size, Action<IntPtr> action)
		{
		}

		private static void WithMarshalledStruct<T>(T structure, Action<IntPtr> action)
		{
		}

		[PreserveSig]
		private static extern int sentry_init(IntPtr options);

		[PreserveSig]
		private static extern int sentry_close();

		[PreserveSig]
		private static extern int sentry_get_crashed_last_run();

		[PreserveSig]
		private static extern int sentry_clear_crashed_last_run();

		[PreserveSig]
		private static extern void sentry_reinstall_backend();

		[PreserveSig]
		private static extern void sentry_app_hang_heartbeat();
	}
}
