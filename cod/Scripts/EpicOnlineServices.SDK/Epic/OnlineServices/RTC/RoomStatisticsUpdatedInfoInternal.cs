using System;

namespace Epic.OnlineServices.RTC
{
	internal struct RoomStatisticsUpdatedInfoInternal : ICallbackInfoInternal, IGettable<RoomStatisticsUpdatedInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_Statistic;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out RoomStatisticsUpdatedInfo other)
		{
			other = default(RoomStatisticsUpdatedInfo);
		}
	}
}
