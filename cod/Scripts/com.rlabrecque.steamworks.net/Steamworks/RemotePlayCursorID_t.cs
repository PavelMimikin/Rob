using System;

namespace Steamworks
{
	[Serializable]
	public struct RemotePlayCursorID_t : IEquatable<RemotePlayCursorID_t>, IComparable<RemotePlayCursorID_t>
	{
		public uint m_RemotePlayCursorID;

		public RemotePlayCursorID_t(uint value)
		{
			m_RemotePlayCursorID = 0u;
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

		public static bool operator ==(RemotePlayCursorID_t x, RemotePlayCursorID_t y)
		{
			return false;
		}

		public static bool operator !=(RemotePlayCursorID_t x, RemotePlayCursorID_t y)
		{
			return false;
		}

		public static explicit operator RemotePlayCursorID_t(uint value)
		{
			return default(RemotePlayCursorID_t);
		}

		public static explicit operator uint(RemotePlayCursorID_t that)
		{
			return 0u;
		}

		public bool Equals(RemotePlayCursorID_t other)
		{
			return false;
		}

		public int CompareTo(RemotePlayCursorID_t other)
		{
			return 0;
		}
	}
}
