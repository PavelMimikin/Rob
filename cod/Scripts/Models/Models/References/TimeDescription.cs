using System;

namespace Models.References
{
	public static class TimeDescription
	{
		public const long Millisecond = 1L;

		public const long Second = 1000L;

		public const long Minute = 60000L;

		public const long Hour = 3600000L;

		public const long Day = 86400000L;

		public const long Week = 604800000L;

		public const long Monday = 0L;

		public const long Tuesday = 86400000L;

		public const long Wednesday = 172800000L;

		public const long Thursday = 259200000L;

		public const long Friday = 345600000L;

		public const long Saturday = 432000000L;

		public const long Sunday = 518400000L;

		private static readonly TimeSpan _gmt3Offset;

		public static long GetTsGmt3(int year = 1970, int month = 1, int day = 1, int hour = 0, int minute = 0, int second = 0, int millisecond = 0)
		{
			return 0L;
		}

		public static long GetTs(int year = 1970, int month = 1, int day = 1, int hour = 0, int minute = 0, int second = 0, int millisecond = 0, TimeSpan offset = default(TimeSpan))
		{
			return 0L;
		}
	}
}
