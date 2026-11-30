using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogGameRoundEndOptions
	{
		public uint WinningTeamId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
