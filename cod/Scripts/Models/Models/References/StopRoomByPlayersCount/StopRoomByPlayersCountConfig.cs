using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.StopRoomByPlayersCount
{
	[BinarySerializable]
	public class StopRoomByPlayersCountConfig
	{
		[CompilerGenerated]
		private readonly long _003CCheckPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPlayersDisconnectTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinPlayersCount_003Ek__BackingField;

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

		public StopRoomByPlayersCountConfig(long checkPeriod, long playersDisconnectTime, int minPlayersCount)
		{
		}
	}
}
