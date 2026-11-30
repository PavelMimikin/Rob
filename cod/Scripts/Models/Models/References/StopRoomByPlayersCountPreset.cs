using System.Runtime.CompilerServices;

namespace Models.References
{
	public class StopRoomByPlayersCountPreset
	{
		[CompilerGenerated]
		private readonly long _003CCheckPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPlayersDisconnectTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinPlayersCount_003Ek__BackingField;

		public static readonly StopRoomByPlayersCountPreset Default;

		public static readonly StopRoomByPlayersCountPreset Disabled;

		public long CheckPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckPeriod_003Ek__BackingField;
			}
		}

		public long PlayersDisconnectTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayersDisconnectTime_003Ek__BackingField;
			}
		}

		public int MinPlayersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMinPlayersCount_003Ek__BackingField;
			}
		}

		private StopRoomByPlayersCountPreset(long checkPeriod, long playersDisconnectTime, int minPlayersCount)
		{
		}
	}
}
