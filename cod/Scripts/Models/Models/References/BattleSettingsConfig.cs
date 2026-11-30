using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.BattlePartyMode;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class BattleSettingsConfig
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> _003CShooterCity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> _003CSectorCenter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> _003CShooterTest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> _003CShooterBlocking_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleSettingsDescription> _003CSettlementSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleSettingsDescription> _003CSettlementSettlement2_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleSettingsDescription> _003CSectorClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleSettingsDescription> _003CClanBattleCity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleSettingsDescription> _003CPrisonPrison_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleSettingsDescription> _003CHubHub_003Ek__BackingField;

		public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> ShooterCity
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterCity_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> SectorCenter
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenter_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> ShooterTest
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterTest_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> ShooterBlocking
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterBlocking_003Ek__BackingField;
			}
		}

		public Func<BattleSettingsDescription> SettlementSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementSettlement_003Ek__BackingField;
			}
		}

		public Func<BattleSettingsDescription> SettlementSettlement2
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementSettlement2_003Ek__BackingField;
			}
		}

		public Func<BattleSettingsDescription> SectorClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorClanBattle_003Ek__BackingField;
			}
		}

		public Func<BattleSettingsDescription> ClanBattleCity
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleCity_003Ek__BackingField;
			}
		}

		public Func<BattleSettingsDescription> PrisonPrison
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonPrison_003Ek__BackingField;
			}
		}

		public Func<BattleSettingsDescription> HubHub
		{
			[CompilerGenerated]
			get
			{
				return _003CHubHub_003Ek__BackingField;
			}
		}

		public BattleSettingsConfig(Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> shooterCity, Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> sectorCenter, Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> shooterTest, Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> shooterBlocking, Func<BattleSettingsDescription> settlementSettlement, Func<BattleSettingsDescription> settlementSettlement2, Func<BattleSettingsDescription> sectorClanBattle, Func<BattleSettingsDescription> clanBattleCity, Func<BattleSettingsDescription> prisonPrison, Func<BattleSettingsDescription> hubHub)
		{
		}
	}
}
