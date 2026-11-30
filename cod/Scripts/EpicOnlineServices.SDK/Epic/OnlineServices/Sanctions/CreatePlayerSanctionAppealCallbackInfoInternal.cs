using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct CreatePlayerSanctionAppealCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreatePlayerSanctionAppealCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_ReferenceId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out CreatePlayerSanctionAppealCallbackInfo other)
		{
			other = default(CreatePlayerSanctionAppealCallbackInfo);
		}
	}
}
