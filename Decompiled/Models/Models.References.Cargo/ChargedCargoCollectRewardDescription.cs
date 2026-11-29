using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class ChargedCargoCollectRewardDescription : MyEnumItem
{
	public Func<CargoDescription> CargoForConversionFunc { get; }

	public CargoDescription CargoForConversion => null;

	public Func<InventoryItemDescription> RewardItemFunc { get; }

	public InventoryItemDescription RewardItem => null;

	public int MinRewardItemsCount { get; }

	public int MaxRewardItemsCount { get; }

	public int BonusRewardMinCount { get; }

	public int BonusRewardMaxCount { get; }

	public ChargedCargoCollectRewardDescription(string id, int index, Func<CargoDescription> cargoForConversionFunc, Func<InventoryItemDescription> rewardItemFunc, int minRewardItemsCount, int maxRewardItemsCount, int bonusRewardMinCount, int bonusRewardMaxCount)
		: base(null, 0)
	{
	}
}
