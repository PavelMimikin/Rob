using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class InventoryCellsSizeDescriptions
{
	public const int TrunkLineLength = 6;

	private static readonly Enum<InventoryCellsSizeDescription> _enum;

	public static ReadOnlyEnum<InventoryCellsSizeDescription> Enum => null;

	public static InventoryCellsSizeDescription BattleCharacter { get; }

	public static InventoryCellsSizeDescription StorageMax { get; }

	public static InventoryCellsSizeDescription StorageSmall { get; }

	public static InventoryCellsSizeDescription StorageMedium { get; }

	public static InventoryCellsSizeDescription StorageBig { get; }

	public static InventoryCellsSizeDescription OpenedStorageSmall { get; }

	public static InventoryCellsSizeDescription OpenedStorageMedium { get; }

	public static InventoryCellsSizeDescription OpenedStorageBig { get; }

	public static InventoryCellsSizeDescription PlotContainerMax { get; }

	public static InventoryCellsSizeDescription PlotContainerMedium { get; }

	public static InventoryCellsSizeDescription PlotContainerSmall { get; }

	public static InventoryCellsSizeDescription PlotContainerMicro { get; }

	public static InventoryCellsSizeDescription FukurouSparkTrunk { get; }

	public static InventoryCellsSizeDescription FukurouTensaTrunk { get; }

	public static InventoryCellsSizeDescription LonghornTitanTrunk { get; }

	public static InventoryCellsSizeDescription LonghornWildTrunk { get; }

	public static InventoryCellsSizeDescription LonghornVanTrunk { get; }

	public static InventoryCellsSizeDescription RoyalETrunk { get; }

	public static InventoryCellsSizeDescription RoyalJTrunk { get; }

	public static InventoryCellsSizeDescription BulettiSoltempraTrunk { get; }

	public static InventoryCellsSizeDescription BattleCharacterLoot { get; }

	public static InventoryCellsSizeDescription ContainerLootMax { get; }

	public static InventoryCellsSizeDescription BuyerLoot { get; }

	public static InventoryCellsSizeDescription CargoOpenWorkbenchSlotMax { get; }

	public static InventoryCellsSizeDescription BuilderLootPage { get; }

	public static InventoryCellsSizeDescription PoliceCarTrunk { get; }

	public static InventoryCellsSizeDescription PoliceLonghornWildTrunk { get; }

	public static InventoryCellsSizeDescription PoliceLonghornOutriderTrunk { get; }

	public static InventoryCellsSizeDescription CopRewardBox { get; }

	public static InventoryCellsSizeDescription PersonalRepositoryMax { get; }

	public static InventoryCellsSizeDescription PoliceBadgeRepository { get; }

	public static InventoryCellsSizeDescription Trader { get; }

	public static InventoryCellsSizeDescription CollectionTable { get; }

	public static InventoryCellsSizeDescription Roulette { get; }

	private static InventoryCellsSizeDescription New(int lineLength, int linesCount, bool isClient = false)
	{
		return null;
	}
}
