using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Container;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Container;

public static class ContainerDescriptions
{
	private static readonly Enum<ContainerDescription> _enum;

	public static ReadOnlyEnum<ContainerDescription> Enum => null;

	public static ContainerDescription SafeAll { get; }

	public static ContainerDescription Shelf { get; }

	public static ContainerDescription CupboardInteractive1 { get; }

	public static ContainerDescription T2CupboardInteractive1 { get; }

	public static ContainerDescription CupboardInteractive3 { get; }

	public static ContainerDescription T2CupboardInteractive3 { get; }

	public static ContainerDescription CupboardInteractive4 { get; }

	public static ContainerDescription T2CupboardInteractive4 { get; }

	public static ContainerDescription CupboardInteractive5 { get; }

	public static ContainerDescription T2CupboardInteractive5 { get; }

	public static ContainerDescription CupboardSmallInteractive1 { get; }

	public static ContainerDescription T2CupboardSmallInteractive1 { get; }

	public static ContainerDescription CupboardSmallInteractive2 { get; }

	public static ContainerDescription T2CupboardSmallInteractive2 { get; }

	public static ContainerDescription TableOfficeInteractive1 { get; }

	public static ContainerDescription TableOfficeInteractive2 { get; }

	public static ContainerDescription T2TableOfficeInteractive2 { get; }

	public static ContainerDescription CupboardInteractive6 { get; }

	public static ContainerDescription CupboardSmallInteractive3 { get; }

	public static ContainerDescription SecretSafe { get; }

	public static ContainerDescription T1WallSafe { get; }

	public static ContainerDescription T2WallSafe { get; }

	public static ContainerDescription T2WeaponStoreSafe { get; }

	public static ContainerDescription T2AmmunitionStoreSafe { get; }

	public static ContainerDescription T3CasinoSafe { get; }

	public static ContainerDescription CupboardSmallInteractive4 { get; }

	public static ContainerDescription BankCell1 { get; }

	public static ContainerDescription BankCell2 { get; }

	public static ContainerDescription EventAtm { get; }

	public static ContainerDescription KitchenContainer1 { get; }

	public static ContainerDescription KitchenContainer2 { get; }

	public static ContainerDescription KitchenContainer3 { get; }

	public static ContainerDescription KitchenContainer4 { get; }

	public static ContainerDescription KitchenContainer6 { get; }

	public static ContainerDescription KitchenContainer7 { get; }

	public static ContainerDescription KitchenContainer9 { get; }

	public static ContainerDescription KitchenContainer10 { get; }

	public static ContainerDescription ToolsContainerSmall { get; }

	public static ContainerDescription ToolsContainerBig { get; }

	public static ContainerDescription BedsideTable { get; }

	public static ContainerDescription CupboardStrip { get; }

	public static ContainerDescription CupboardWeaponEquip { get; }

	public static ContainerDescription CupboardMinimarket { get; }

	public static ContainerDescription CupboardJewellry { get; }

	public static ContainerDescription CupboardHotel { get; }

	public static ContainerDescription BankSafe { get; }

	public static ContainerDescription CupboardPokerRoom { get; }

	private static ContainerDescription New(string id, ContainerTypeDescription containerType, ContainerDrillDescription containerDrill, long unlockTime, IReadOnlyDictionary<CumulativeItemTypeDescription, int> pointsByCumulativeItem)
	{
		return null;
	}
}
