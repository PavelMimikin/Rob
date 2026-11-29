using Framework.Core.Identified;

namespace Models.References.Builder;

public class PlotBuilderSlotTypeDescription : Identified
{
	public bool IsBuilding { get; }

	public bool IsFurniture { get; }

	public bool IsUpgrade { get; }

	public static PlotBuilderSlotTypeDescription MainBuilding { get; }

	public static PlotBuilderSlotTypeDescription CompoundWall { get; }

	public static PlotBuilderSlotTypeDescription Outbuilding { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingCargoOpenWorkbench { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingStorage { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingShelving { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingStorage { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingShelving { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingCargoOpenWorkbenchUpgradeSpeedup { get; }

	public static PlotBuilderSlotTypeDescription CollectionTableUpgrade { get; }

	public static PlotBuilderSlotTypeDescription MoneyWorkbenchUpgradeSpeedup { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCargoOpenWorkbench { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCargoOpenWorkbenchUpgradeSpeedup { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingFirstAidCabinet { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingFirstAidCabinet { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingCargoExchangeWorkbenchSpeedupUpgrade { get; }

	public static PlotBuilderSlotTypeDescription MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCargoExchangeWorkbenchSpeedupUpgrade { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade { get; }

	public static PlotBuilderSlotTypeDescription CryptoWorkbench { get; }

	public static PlotBuilderSlotTypeDescription CryptoWorkbenchVideoCard { get; }

	public static PlotBuilderSlotTypeDescription CryptoWorkbenchEfficiencyUpgrade { get; }

	public static PlotBuilderSlotTypeDescription CryptoWorkbenchSpeedupUpgrade { get; }

	public static PlotBuilderSlotTypeDescription CargoProductionWorkbench { get; }

	public static PlotBuilderSlotTypeDescription CargoProductionWorkbenchUpgradeResultWeights { get; }

	public static PlotBuilderSlotTypeDescription CargoChargeWorkbench { get; }

	public static PlotBuilderSlotTypeDescription CargoChargeWorkbenchSpeedupUpgrade { get; }

	public static PlotBuilderSlotTypeDescription CollectionTable { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCollectionTable { get; }

	public static PlotBuilderSlotTypeDescription OutbuildingCollectionTableUpgrade { get; }

	private PlotBuilderSlotTypeDescription(string id, bool isBuilding, bool isFurniture, bool isUpgrade)
		: base(null)
	{
	}

	private static PlotBuilderSlotTypeDescription CreateBuilding(string id)
	{
		return null;
	}

	private static PlotBuilderSlotTypeDescription CreateFurniture(string id)
	{
		return null;
	}

	private static PlotBuilderSlotTypeDescription CreateUpgrade(string id)
	{
		return null;
	}
}
