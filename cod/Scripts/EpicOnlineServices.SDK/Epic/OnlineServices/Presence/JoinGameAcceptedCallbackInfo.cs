using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct JoinGameAcceptedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String JoinInfo
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ulong UiEventId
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
