using System;

namespace Epic.OnlineServices.KWS
{
	internal struct UpdateParentEmailCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateParentEmailCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UpdateParentEmailCallbackInfo other)
		{
			other = default(UpdateParentEmailCallbackInfo);
		}
	}
}
