using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct OnQueryDefinitionsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryDefinitionsCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnQueryDefinitionsCompleteCallbackInfo other)
		{
			other = default(OnQueryDefinitionsCompleteCallbackInfo);
		}
	}
}
