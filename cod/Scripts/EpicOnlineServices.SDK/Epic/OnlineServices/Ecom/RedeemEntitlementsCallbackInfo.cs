using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct RedeemEntitlementsCallbackInfo : ICallbackInfo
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

		public uint RedeemedEntitlementIdsCount
		{
			[IsReadOnly]
			get;
			set; }

		public uint PreviouslyRedeemedEntitlementIdsCount
		{
			[IsReadOnly]
			get;
			set; }

		public uint InvalidEntitlementIdsCount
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
