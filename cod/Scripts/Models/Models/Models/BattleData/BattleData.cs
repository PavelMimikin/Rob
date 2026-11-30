using System.Runtime.CompilerServices;
using Models.Data;
using Models.Data.Clan;
using Models.Data.Role;
using Models.Data.SettingsOverride;
using Models.Data.Settlement;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Location;

namespace Models.Models.BattleData
{
	public class BattleData : IBattleData
	{
		[CompilerGenerated]
		private readonly WorldData _003CWorldData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopsRoleData _003CCopsRoleData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CitizensRoleData _003CCitizensRoleData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RobbersRoleData _003CRobbersRoleData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WorldSettingsOverrideData _003CWorldSettingsOverrideData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShooterData _003CShooterData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementData _003CSettlementData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleData _003CClanBattleData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamPositionsData _003CClanBattleAttackTeamPositionsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamPositionsData _003CClanBattleDefendTeamPositionsData_003Ek__BackingField;

		public WorldData WorldData
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldData_003Ek__BackingField;
			}
		}

		public CopsRoleData CopsRoleData
		{
			[CompilerGenerated]
			get
			{
				return _003CCopsRoleData_003Ek__BackingField;
			}
		}

		public CitizensRoleData CitizensRoleData
		{
			[CompilerGenerated]
			get
			{
				return _003CCitizensRoleData_003Ek__BackingField;
			}
		}

		public RobbersRoleData RobbersRoleData
		{
			[CompilerGenerated]
			get
			{
				return _003CRobbersRoleData_003Ek__BackingField;
			}
		}

		public WorldSettingsOverrideData WorldSettingsOverrideData
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldSettingsOverrideData_003Ek__BackingField;
			}
		}

		public ShooterData ShooterData
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterData_003Ek__BackingField;
			}
		}

		public SettlementData SettlementData
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementData_003Ek__BackingField;
			}
		}

		public ClanBattleData ClanBattleData
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleData_003Ek__BackingField;
			}
		}

		public ClanBattleTeamPositionsData ClanBattleAttackTeamPositionsData
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleAttackTeamPositionsData_003Ek__BackingField;
			}
		}

		public ClanBattleTeamPositionsData ClanBattleDefendTeamPositionsData
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleDefendTeamPositionsData_003Ek__BackingField;
			}
		}

		public BattleData(LocationDescription location, BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationBoundsModel locationBoundsModel)
		{
		}

		public BattleData(LocationDescription location, BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationBoundsModel locationBoundsModel, SettlementData settlementData)
		{
		}
	}
}
