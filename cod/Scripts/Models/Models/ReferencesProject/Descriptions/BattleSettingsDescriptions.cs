using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;
using Models.References.Battle;
using Models.References.Location;

namespace Models.ReferencesProject.Descriptions
{
	public static class BattleSettingsDescriptions
	{
		private static readonly Enum<BattleSettingsDescription> _enum;

		private const int _noRobberyMaxCopsCount = 0;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CSectorClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CTestSettlementShooter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CCityShooterSolo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CCityShooterParty_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CCityClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CTestShooter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CPrison_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CHub_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleSettingsDescription _003CSectorCenter_003Ek__BackingField;

		public static ReadOnlyEnum<BattleSettingsDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleSettingsDescription Settlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription SectorClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorClanBattle_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription TestSettlementShooter
		{
			[CompilerGenerated]
			get
			{
				return _003CTestSettlementShooter_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription CityShooterSolo
		{
			[CompilerGenerated]
			get
			{
				return _003CCityShooterSolo_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription CityShooterParty
		{
			[CompilerGenerated]
			get
			{
				return _003CCityShooterParty_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription CityClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CCityClanBattle_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription TestShooter
		{
			[CompilerGenerated]
			get
			{
				return _003CTestShooter_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription Prison
		{
			[CompilerGenerated]
			get
			{
				return _003CPrison_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription Hub
		{
			[CompilerGenerated]
			get
			{
				return _003CHub_003Ek__BackingField;
			}
		}

		public static BattleSettingsDescription SectorCenter
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenter_003Ek__BackingField;
			}
		}

		private static BattleSettingsDescription New(string id, LocationCharacterSlotsDescription characterSlots, PlayerRoleDescription startRole, int maxCopsCount)
		{
			return null;
		}
	}
}
