using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct WriteFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileDataCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_DataBufferLengthBytes;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out WriteFileDataCallbackInfo other)
		{
			other = default(WriteFileDataCallbackInfo);
		}
	}
}
