using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions
{
	public static class BattleModeDescriptions
	{
		private static readonly Enum<BattleModeDescription> _enum;

		[CompilerGenerated]
		private static readonly BattleModeDescription _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleModeDescription _003CShooter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleModeDescription _003CClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleModeDescription _003CPrison_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleModeDescription _003CHub_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleModeDescription _003CSectorCenter_003Ek__BackingField;

		public static ReadOnlyEnum<BattleModeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleModeDescription Settlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement_003Ek__BackingField;
			}
		}

		public static BattleModeDescription Shooter
		{
			[CompilerGenerated]
			get
			{
				return _003CShooter_003Ek__BackingField;
			}
		}

		public static BattleModeDescription ClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattle_003Ek__BackingField;
			}
		}

		public static BattleModeDescription Prison
		{
			[CompilerGenerated]
			get
			{
				return _003CPrison_003Ek__BackingField;
			}
		}

		public static BattleModeDescription Hub
		{
			[CompilerGenerated]
			get
			{
				return _003CHub_003Ek__BackingField;
			}
		}

		public static BattleModeDescription SectorCenter
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenter_003Ek__BackingField;
			}
		}

		private static BattleModeDescription New(string id, bool canTakeItemInHands, bool canDealDamage, long cargoRemoveDelay, int cargoMaxCount)
		{
			return null;
		}
	}
}
