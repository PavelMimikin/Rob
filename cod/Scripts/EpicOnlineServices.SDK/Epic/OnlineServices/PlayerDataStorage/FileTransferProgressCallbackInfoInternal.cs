using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct FileTransferProgressCallbackInfoInternal : ICallbackInfoInternal, IGettable<FileTransferProgressCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_BytesTransferred;

		private uint m_TotalFileSizeBytes;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out FileTransferProgressCallbackInfo other)
		{
			other = default(FileTransferProgressCallbackInfo);
		}
	}
}
