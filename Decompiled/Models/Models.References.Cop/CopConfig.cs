using System;
using System.Collections.Generic;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Cop;

[BinarySerializable]
public class CopConfig
{
	public long ArrestLootTime { get; }

	public long ArrestCargoExchangerTime { get; }

	public float ArrestRobberLootCostModifier { get; }

	public float ArrestRobberCharacterCostModifier { get; }

	public float ArrestCargoExchangerCashModifier { get; }

	public int ArrestCopLootReward { get; }

	public int ArrestRobberLootBaseReward { get; }

	public int ArrestVehicleLootBaseReward { get; }

	public float KilledRobberEquipCostPercentToCopReward { get; }

	public float AoeRewardRadius { get; }

	public float AoeRewardSqrRadius { get; }

	public long RefillEquipTime { get; }

	public long ChangeRoleCooldown { get; }

	public int SalaryLimit { get; }

	public long ArrestCashLootNodeTime { get; }

	public float ArrestCashLootNodeRewardModifier { get; }

	public long CopDamageRegistrationTimeout { get; }

	public float CopDamageToKnockedOutRobberModifier { get; }

	public long CopCryBuffTime { get; }

	public float CopCryBuffModifier { get; }

	public long CopSirenBuffTime { get; }

	public float CopSirenBuffModifier { get; }

	public int CopSirenRadius { get; }

	public int CopSirenSqrRadius { get; }

	public long CopReinforcementBuffTime { get; }

	public float CopReinforcementBuffModifier { get; }

	public Lazy<HashSet<CopPresetDescription>> CopReinforcementFreePresetsLazy { get; }

	public HashSet<CopPresetDescription> CopReinforcementFreePresets => null;

	public Func<CopPresetDescription> CopReinforcementDefaultPresetFunc { get; }

	public CopPresetDescription CopReinforcementDefaultPreset => null;

	public Func<InventoryItemDescription> PoliceRadioItemFunc { get; }

	public InventoryItemDescription PoliceRadioItem => null;

	public IReadOnlyList<CopDefaultPresetStage> DefaultPresetStages { get; }

	public int KillRobberReward { get; }

	public int ArrestRobberReward { get; }

	public long RespawnImmuneTime { get; }

	public long CopRecruitingReadyCheckDuration { get; }

	public CopConfig(long arrestLootTime, long arrestCargoExchangerTime, float arrestRobberLootCostModifier, float arrestRobberCharacterCostModifier, float arrestCargoExchangerCashModifier, int arrestCopLootReward, int arrestRobberLootBaseReward, int arrestVehicleLootBaseReward, float killedRobberEquipCostPercentToCopReward, float aoeRewardRadius, long refillEquipTime, long changeRoleCooldown, int salaryLimit, long arrestCashLootNodeTime, float arrestCashLootNodeRewardModifier, long copDamageRegistrationTimeout, Func<InventoryItemDescription> policeRadioItemFunc, IReadOnlyList<CopDefaultPresetStage> defaultPresetStages, int killRobberReward, int arrestRobberReward, long copCryBuffTime, float copCryBuffModifier, long copSirenBuffTime, float copSirenBuffModifier, int copSirenRadius, int copSirenSqrRadius, float copDamageToKnockedOutRobberModifier, long respawnImmuneTime, long copReinforcementBuffTime, float copReinforcementBuffModifier, Lazy<HashSet<CopPresetDescription>> copReinforcementFreePresetsLazy, Func<CopPresetDescription> copReinforcementDefaultPresetFunc, long copRecruitingReadyCheckDuration)
	{
	}
}
