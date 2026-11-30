using System;

namespace Steamworks
{
	[Serializable]
	public struct TimelineEventHandle_t : IEquatable<TimelineEventHandle_t>, IComparable<TimelineEventHandle_t>
	{
		public ulong m_TimelineEventHandle;

		public TimelineEventHandle_t(ulong value)
		{
			m_TimelineEventHandle = 0uL;
		}

		public override string ToString()
		{
			return null;
		}

		public override bool Equals(object other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(TimelineEventHandle_t x, TimelineEventHandle_t y)
		{
			return false;
		}

		public static bool operator !=(TimelineEventHandle_t x, TimelineEventHandle_t y)
		{
			return false;
		}

		public static explicit operator TimelineEventHandle_t(ulong value)
		{
			return default(TimelineEventHandle_t);
		}

		public static explicit operator ulong(TimelineEventHandle_t that)
		{
			return 0uL;
		}

		public bool Equals(TimelineEventHandle_t other)
		{
			return false;
		}

		public int CompareTo(TimelineEventHandle_t other)
		{
			return 0;
		}
	}
}
