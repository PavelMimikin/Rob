using System.Runtime.CompilerServices;

namespace GameStates
{
	public class ConnectionState
	{
		[CompilerGenerated]
		private readonly AuthorizationInfo _003CAuthorizationInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RoomConnectionInfo _003CUserConnectionInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RoomConnectionInfo _003CRegionUserConnectionInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RoomConnectionInfo _003CBattleConnectionInfo_003Ek__BackingField;

		public bool NeedReconnect { get; set; }

		public bool IsReplaced { get; set; }

		public int GameRequestAttempts { get; set; }

		public AuthorizationInfo AuthorizationInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CAuthorizationInfo_003Ek__BackingField;
			}
		}

		public RoomConnectionInfo UserConnectionInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CUserConnectionInfo_003Ek__BackingField;
			}
		}

		public RoomConnectionInfo RegionUserConnectionInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserConnectionInfo_003Ek__BackingField;
			}
		}

		public RoomConnectionInfo BattleConnectionInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleConnectionInfo_003Ek__BackingField;
			}
		}
	}
}
