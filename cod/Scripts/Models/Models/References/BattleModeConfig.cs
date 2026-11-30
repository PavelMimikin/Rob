using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class BattleModeConfig
	{
		[CompilerGenerated]
		private readonly Func<BattleModeDescription> _003CSettlementFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleModeDescription> _003CShooterFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleModeDescription> _003CClanBattleFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleModeDescription> _003CPrisonFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleModeDescription> _003CHubFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleModeDescription> _003CSectorCenterFunc_003Ek__BackingField;

		public Func<BattleModeDescription> SettlementFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementFunc_003Ek__BackingField;
			}
		}

		public BattleModeDescription Settlement
		{
			get
			{
				return null;
			}
		}

		public Func<BattleModeDescription> ShooterFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterFunc_003Ek__BackingField;
			}
		}

		public BattleModeDescription Shooter
		{
			get
			{
				return null;
			}
		}

		public Func<BattleModeDescription> ClanBattleFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleFunc_003Ek__BackingField;
			}
		}

		public BattleModeDescription ClanBattle
		{
			get
			{
				return null;
			}
		}

		public Func<BattleModeDescription> PrisonFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonFunc_003Ek__BackingField;
			}
		}

		public BattleModeDescription Prison
		{
			get
			{
				return null;
			}
		}

		public Func<BattleModeDescription> HubFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHubFunc_003Ek__BackingField;
			}
		}

		public BattleModeDescription Hub
		{
			get
			{
				return null;
			}
		}

		public Func<BattleModeDescription> SectorCenterFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenterFunc_003Ek__BackingField;
			}
		}

		public BattleModeDescription SectorCenter
		{
			get
			{
				return null;
			}
		}

		public BattleModeConfig(Func<BattleModeDescription> settlementFunc, Func<BattleModeDescription> shooterFunc, Func<BattleModeDescription> clanBattleFunc, Func<BattleModeDescription> prisonFunc, Func<BattleModeDescription> hubFunc, Func<BattleModeDescription> sectorCenterFunc)
		{
		}
	}
}
