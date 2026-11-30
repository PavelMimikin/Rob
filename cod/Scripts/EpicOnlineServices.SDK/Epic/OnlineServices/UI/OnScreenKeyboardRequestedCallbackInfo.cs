using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct OnScreenKeyboardRequestedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public OnScreenKeyboardType Type
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
