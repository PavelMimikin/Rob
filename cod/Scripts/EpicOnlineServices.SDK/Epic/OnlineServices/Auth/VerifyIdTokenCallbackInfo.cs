using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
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

		public Utf8String ApplicationId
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

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsExternalAccountInfoPresent
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType ExternalAccountIdType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ExternalAccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ExternalAccountDisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Platform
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
