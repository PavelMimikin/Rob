namespace Utils.Sentry.TPSO
{
	public static class CrashCases
	{
		public static class SerilogFormat
		{
			public const string SENTRY_SPECIAL_CRASH_TRACKER = "{Message:lj}{NewLine}Context: {context}{NewLine}[{Timestamp:HH:mm:ss.fff}] Frame: {frame_count}{NewLine}{Exception}";
		}

		public const char LogSeparator = '\u001f';
	}
}
