using System;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cargo;

public static class ChargedCargoCollectRewardDescriptions
{
	private static Enum<ChargedCargoCollectRewardDescription> _enum;

	public static ReadOnlyEnum<ChargedCargoCollectRewardDescription> Enum => null;

	public static ChargedCargoCollectRewardDescription BushMature1 { get; }

	public static ChargedCargoCollectRewardDescription BushMature2 { get; }

	public static ChargedCargoCollectRewardDescription BushMature3 { get; }

	private static ChargedCargoCollectRewardDescription New(string id, Func<CargoDescription> cargoForConversion, Func<InventoryItemDescription> rewardItemFunc, int minRewardItemsCount, int maxRewardItemsCount, int bonusRewardMinCount, int bonusRewardMaxCount)
	{
		return null;
	}
}
