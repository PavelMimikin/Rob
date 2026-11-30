using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_TotalFileSizeBytes;

		private int m_IsLastChunk;

		private uint m_DataChunkLengthBytes;

		private IntPtr m_DataChunk;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out ReadFileDataCallbackInfo other)
		{
			other = default(ReadFileDataCallbackInfo);
		}
	}
}
