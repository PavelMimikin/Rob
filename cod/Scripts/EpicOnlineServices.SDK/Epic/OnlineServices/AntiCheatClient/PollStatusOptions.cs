using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct PollStatusOptions
	{
		public uint OutMessageLength
		{
			[IsReadOnly]
			get;
			set; }
	}
}
