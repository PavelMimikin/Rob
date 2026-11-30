using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct OnDisplaySettingsUpdatedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsVisible
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsExclusiveInput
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
