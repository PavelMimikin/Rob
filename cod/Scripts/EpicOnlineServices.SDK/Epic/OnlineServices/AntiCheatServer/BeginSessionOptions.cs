using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct BeginSessionOptions
	{
		public uint RegisterTimeoutSeconds
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ServerName
		{
			[IsReadOnly]
			get;
			set; }

		public bool EnableGameplayData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
