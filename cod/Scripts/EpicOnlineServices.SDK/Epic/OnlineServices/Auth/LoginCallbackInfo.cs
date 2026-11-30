using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct LoginCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public PinGrantInfo? PinGrantInfo
		{
			[IsReadOnly]
			get;
			set; }

		public ContinuanceToken ContinuanceToken
		{
			[IsReadOnly]
			get;
			set; }

		public AccountFeatureRestrictedInfo? AccountFeatureRestrictedInfo_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId SelectedAccountId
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
