using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogGameRoundStartOptions
	{
		public Utf8String SessionIdentifier
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LevelName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ModeName
		{
			[IsReadOnly]
			get;
			set; }

		public uint RoundTimeSeconds
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonGameRoundCompetitionType CompetitionType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
