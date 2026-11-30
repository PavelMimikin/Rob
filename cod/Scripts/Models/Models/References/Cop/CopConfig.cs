using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Cop
{
	[BinarySerializable]
	public class CopConfig
	{
		[CompilerGenerated]
		private readonly long _003CArrestLootTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CArrestCargoExchangerTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArrestRobberLootCostModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArrestRobberCharacterCostModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArrestCargoExchangerCashModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArrestCopLootReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArrestRobberLootBaseReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArrestVehicleLootBaseReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CKilledRobberEquipCostPercentToCopReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAoeRewardRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAoeRewardSqrRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRefillEquipTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CChangeRoleCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSalaryLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CArrestCashLootNodeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArrestCashLootNodeRewardModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCopDamageRegistrationTimeout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCopDamageToKnockedOutRobberModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCopCryBuffTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCopCryBuffModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCopSirenBuffTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCopSirenBuffModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCopSirenRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCopSirenSqrRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCopReinforcementBuffTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCopReinforcementBuffModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<CopPresetDescription>> _003CCopReinforcementFreePresetsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CopPresetDescription> _003CCopReinforcementDefaultPresetFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CPoliceRadioItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<CopDefaultPresetStage> _003CDefaultPresetStages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CKillRobberReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArrestRobberReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRespawnImmuneTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCopRecruitingReadyCheckDuration_003Ek__BackingField;

		public long ArrestLootTime
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestLootTime_003Ek__BackingField;
			}
		}

		public long ArrestCargoExchangerTime
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCargoExchangerTime_003Ek__BackingField;
			}
		}

		public float ArrestRobberLootCostModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestRobberLootCostModifier_003Ek__BackingField;
			}
		}

		public float ArrestRobberCharacterCostModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestRobberCharacterCostModifier_003Ek__BackingField;
			}
		}

		public float ArrestCargoExchangerCashModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCargoExchangerCashModifier_003Ek__BackingField;
			}
		}

		public int ArrestCopLootReward
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCopLootReward_003Ek__BackingField;
			}
		}

		public int ArrestRobberLootBaseReward
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestRobberLootBaseReward_003Ek__BackingField;
			}
		}

		public int ArrestVehicleLootBaseReward
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestVehicleLootBaseReward_003Ek__BackingField;
			}
		}

		public float KilledRobberEquipCostPercentToCopReward
		{
			[CompilerGenerated]
			get
			{
				return _003CKilledRobberEquipCostPercentToCopReward_003Ek__BackingField;
			}
		}

		public float AoeRewardRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CAoeRewardRadius_003Ek__BackingField;
			}
		}

		public float AoeRewardSqrRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CAoeRewardSqrRadius_003Ek__BackingField;
			}
		}

		public long RefillEquipTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRefillEquipTime_003Ek__BackingField;
			}
		}

		public long ChangeRoleCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeRoleCooldown_003Ek__BackingField;
			}
		}

		public int SalaryLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CSalaryLimit_003Ek__BackingField;
			}
		}

		public long ArrestCashLootNodeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCashLootNodeTime_003Ek__BackingField;
			}
		}

		public float ArrestCashLootNodeRewardModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCashLootNodeRewardModifier_003Ek__BackingField;
			}
		}

		public long CopDamageRegistrationTimeout
		{
			[CompilerGenerated]
			get
			{
				return _003CCopDamageRegistrationTimeout_003Ek__BackingField;
			}
		}

		public float CopDamageToKnockedOutRobberModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CCopDamageToKnockedOutRobberModifier_003Ek__BackingField;
			}
		}

		public long CopCryBuffTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCryBuffTime_003Ek__BackingField;
			}
		}

		public float CopCryBuffModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCryBuffModifier_003Ek__BackingField;
			}
		}

		public long CopSirenBuffTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenBuffTime_003Ek__BackingField;
			}
		}

		public float CopSirenBuffModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenBuffModifier_003Ek__BackingField;
			}
		}

		public int CopSirenRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenRadius_003Ek__BackingField;
			}
		}

		public int CopSirenSqrRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CCopSirenSqrRadius_003Ek__BackingField;
			}
		}

		public long CopReinforcementBuffTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCopReinforcementBuffTime_003Ek__BackingField;
			}
		}

		public float CopReinforcementBuffModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CCopReinforcementBuffModifier_003Ek__BackingField;
			}
		}

		public Lazy<HashSet<CopPresetDescription>> CopReinforcementFreePresetsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CCopReinforcementFreePresetsLazy_003Ek__BackingField;
			}
		}

		public HashSet<CopPresetDescription> CopReinforcementFreePresets
		{
			get
			{
				return null;
			}
		}

		public Func<CopPresetDescription> CopReinforcementDefaultPresetFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCopReinforcementDefaultPresetFunc_003Ek__BackingField;
			}
		}

		public CopPresetDescription CopReinforcementDefaultPreset
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> PoliceRadioItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadioItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription PoliceRadioItem
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<CopDefaultPresetStage> DefaultPresetStages
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultPresetStages_003Ek__BackingField;
			}
		}

		public int KillRobberReward
		{
			[CompilerGenerated]
			get
			{
				return _003CKillRobberReward_003Ek__BackingField;
			}
		}

		public int ArrestRobberReward
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestRobberReward_003Ek__BackingField;
			}
		}

		public long RespawnImmuneTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnImmuneTime_003Ek__BackingField;
			}
		}

		public long CopRecruitingReadyCheckDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRecruitingReadyCheckDuration_003Ek__BackingField;
			}
		}

		public CopConfig(long arrestLootTime, long arrestCargoExchangerTime, float arrestRobberLootCostModifier, float arrestRobberCharacterCostModifier, float arrestCargoExchangerCashModifier, int arrestCopLootReward, int arrestRobberLootBaseReward, int arrestVehicleLootBaseReward, float killedRobberEquipCostPercentToCopReward, float aoeRewardRadius, long refillEquipTime, long changeRoleCooldown, int salaryLimit, long arrestCashLootNodeTime, float arrestCashLootNodeRewardModifier, long copDamageRegistrationTimeout, Func<InventoryItemDescription> policeRadioItemFunc, IReadOnlyList<CopDefaultPresetStage> defaultPresetStages, int killRobberReward, int arrestRobberReward, long copCryBuffTime, float copCryBuffModifier, long copSirenBuffTime, float copSirenBuffModifier, int copSirenRadius, int copSirenSqrRadius, float copDamageToKnockedOutRobberModifier, long respawnImmuneTime, long copReinforcementBuffTime, float copReinforcementBuffModifier, Lazy<HashSet<CopPresetDescription>> copReinforcementFreePresetsLazy, Func<CopPresetDescription> copReinforcementDefaultPresetFunc, long copRecruitingReadyCheckDuration)
		{
		}
	}
}
