using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct QueryJoinRoomTokenOptionsInternal : ISettable<QueryJoinRoomTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_TargetUserIds;

		private uint m_TargetUserIdsCount;

		private IntPtr m_TargetUserIpAddresses;

		public void Set(ref QueryJoinRoomTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
