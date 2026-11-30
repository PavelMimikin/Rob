using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct SetGameSessionIdOptions
	{
		public Utf8String GameSessionId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
