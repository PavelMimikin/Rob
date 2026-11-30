using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct BeginSessionOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatClientMode Mode
		{
			[IsReadOnly]
			get;
			set; }
	}
}
