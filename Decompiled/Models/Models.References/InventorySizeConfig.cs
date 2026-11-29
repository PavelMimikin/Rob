using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class InventorySizeConfig
{
	public int TrunkLineLength { get; }

	public int MinDynamicLineCount { get; }

	public InventoryCellsSizeDescription BattleCharacter => null;

	public InventoryCellsSizeDescription StorageMax => null;

	public InventoryCellsSizeDescription PlotContainerMax => null;

	public InventoryCellsSizeDescription BattleCharacterLoot => null;

	public InventoryCellsSizeDescription ContainerLootMax => null;

	public InventoryCellsSizeDescription BuyerLoot => null;

	public InventoryCellsSizeDescription CargoOpenWorkbenchSlotMax => null;

	public InventoryCellsSizeDescription BuilderLootPage => null;

	public InventoryCellsSizeDescription Trader => null;

	public InventoryCellsSizeDescription CollectionTable => null;

	public InventoryCellsSizeDescription CopRewardBox => null;

	public InventoryCellsSizeDescription Roulette => null;

	public InventoryCellsSizeDescription PersonalRepositoryMax => null;

	public InventoryCellsSizeDescription PoliceBadgeRepository => null;

	public Func<InventoryCellsSizeDescription> BattleCharacterFunc { get; }

	public Func<InventoryCellsSizeDescription> StorageMaxFunc { get; }

	public Func<InventoryCellsSizeDescription> PlotContainerMaxFunc { get; }

	public Func<InventoryCellsSizeDescription> BattleCharacterLootFunc { get; }

	public Func<InventoryCellsSizeDescription> ContainerLootMaxFunc { get; }

	public Func<InventoryCellsSizeDescription> BuyerLootFunc { get; }

	public Func<InventoryCellsSizeDescription> CargoOpenWorkbenchSlotMaxFunc { get; }

	public Func<InventoryCellsSizeDescription> BuilderLootPageFunc { get; }

	public Func<InventoryCellsSizeDescription> TraderFunc { get; }

	public Func<InventoryCellsSizeDescription> CollectionTableFunc { get; }

	public Func<InventoryCellsSizeDescription> CopRewardBoxFunc { get; }

	public Func<InventoryCellsSizeDescription> RouletteFunc { get; }

	public Func<InventoryCellsSizeDescription> PersonalRepositoryMaxFunc { get; }

	public Func<InventoryCellsSizeDescription> PoliceBadgeRepositoryFunc { get; }

	public InventorySizeConfig(int trunkLineLength, int minDynamicLineCount, Func<InventoryCellsSizeDescription> battleCharacterFunc, Func<InventoryCellsSizeDescription> storageMaxFunc, Func<InventoryCellsSizeDescription> plotContainerMaxFunc, Func<InventoryCellsSizeDescription> battleCharacterLootFunc, Func<InventoryCellsSizeDescription> containerLootMaxFunc, Func<InventoryCellsSizeDescription> buyerLootFunc, Func<InventoryCellsSizeDescription> cargoOpenWorkbenchSlotMaxFunc, Func<InventoryCellsSizeDescription> builderLootPageFunc, Func<InventoryCellsSizeDescription> traderFunc, Func<InventoryCellsSizeDescription> collectionTableFunc, Func<InventoryCellsSizeDescription> copRewardBoxFunc, Func<InventoryCellsSizeDescription> rouletteFunc, Func<InventoryCellsSizeDescription> personalRepositoryMaxFunc, Func<InventoryCellsSizeDescription> policeBadgeRepositoryFunc)
	{
	}
}
