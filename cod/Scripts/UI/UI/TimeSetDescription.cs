using System;

namespace UI
{
	public static class TimeSetDescription
	{
		public enum TimeFormat
		{
			Static = 0,
			Dynamic = 1,
			HHmm = 2,
			Static_Xd_Xh = 3,
			Extra_Static_Xd_Xh = 4,
			RawSeconds = 5
		}

		private const char _dynamicTimerSeparator = ':';

		internal static ITimeAbbreviations _timeAbbreviations;

		private static char[] _buffer;

		private static int _length;

		public static string GetTimerText(TimeSpan timeSpan, TimeFormat format)
		{
			return null;
		}

		public static string GetTimerText(long timeInMilliseconds, TimeFormat format)
		{
			return null;
		}

		public static string GetTimerText(double timeInMilliseconds, TimeFormat format)
		{
			return null;
		}

		public static ReadOnlySpan<char> GetTimerChars(TimeSpan timeSpan, TimeFormat format)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public static ReadOnlySpan<char> GetTimerChars(long timeInMilliseconds, TimeFormat format)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public static TimeSpan GetTimeSpanWithShift(long ms)
		{
			return default(TimeSpan);
		}

		public static string GetTimerTextCeiledToHours(long ms)
		{
			return null;
		}

		private static long CeilMsToHourBoundary(long ms)
		{
			return 0L;
		}

		private static ReadOnlySpan<char> BuildFromSpan(TimeSpan span, TimeFormat format)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> BuildFromSpanRawSecondFormat(TimeSpan span)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> BuildFromSpanStaticXdXhFormat(int days, int hours, int minutes)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> BuildFromSpanExtraStaticXdXhFormat(int days, int hours, int minutes)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> BuildFromSpanHHmmFormat(int hours, int minutes)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> BuildFromSpanDynamicFormat(TimeSpan span, int minutes, int seconds)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> BuildFromSpanStaticFormat(int days, int hours, int minutes, int seconds)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static ReadOnlySpan<char> GetChars()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		private static void Append(char value)
		{
		}

		private static void Append(string value)
		{
		}

		private static void Append(int value, int minDigits = 1)
		{
		}

		private static void EnsureCapacity(int additionalLength)
		{
		}
	}
}
