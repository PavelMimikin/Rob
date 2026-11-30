using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct VerifyIdTokenCallbackInfo : ICallbackInfo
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

		public ProductUserId ProductUserId
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsAccountInfoPresent
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType AccountIdType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Platform
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeviceType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ClientId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SandboxId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeploymentId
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
