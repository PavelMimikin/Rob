using System;

namespace Epic.OnlineServices.RTCData
{
	internal struct DataReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DataReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		private IntPtr m_ParticipantId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out DataReceivedCallbackInfo other)
		{
			other = default(DataReceivedCallbackInfo);
		}
	}
}
