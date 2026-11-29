using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input;

public class UseEntityCommandDescription : EnumItem
{
	private static readonly Enum<UseEntityCommandDescription> _enum;

	public static ReadOnlyEnum<UseEntityCommandDescription> Enum => null;

	public bool CheckInteract { get; }

	public static UseEntityCommandDescription UnlockStart { get; }

	public static UseEntityCommandDescription UnlockStartWithLockpick { get; }

	public static UseEntityCommandDescription UnlockStop { get; }

	public static UseEntityCommandDescription Open { get; }

	public static UseEntityCommandDescription Close { get; }

	public static UseEntityCommandDescription EnterVehicle { get; }

	public static UseEntityCommandDescription StartLeaveVehicle { get; }

	public static UseEntityCommandDescription StopLeaveVehicle { get; }

	public static UseEntityCommandDescription TakeLootStart { get; }

	public static UseEntityCommandDescription TakeLootStop { get; }

	public static UseEntityCommandDescription ArrestStart { get; }

	public static UseEntityCommandDescription ArrestStop { get; }

	public static UseEntityCommandDescription InterruptArrestingStart { get; }

	public static UseEntityCommandDescription InterruptArrestingStop { get; }

	public static UseEntityCommandDescription TakeLootNodeStart { get; }

	public static UseEntityCommandDescription TakeLootNodeStop { get; }

	public static UseEntityCommandDescription ReviveCharacterStart { get; }

	public static UseEntityCommandDescription ReviveCharacterStop { get; }

	public static UseEntityCommandDescription BreakCollider { get; }

	public static UseEntityCommandDescription RefillEquipStart { get; }

	public static UseEntityCommandDescription RefillEquipStop { get; }

	public static UseEntityCommandDescription ArrestLootStart { get; }

	public static UseEntityCommandDescription ArrestLootStop { get; }

	public static UseEntityCommandDescription TakeCargoStart { get; }

	public static UseEntityCommandDescription TakeCargoStop { get; }

	public static UseEntityCommandDescription SetDrillStart { get; }

	public static UseEntityCommandDescription SetDrillStop { get; }

	public static UseEntityCommandDescription RemoveDrillStart { get; }

	public static UseEntityCommandDescription RemoveDrillStop { get; }

	public static UseEntityCommandDescription GetAccessStart { get; }

	public static UseEntityCommandDescription GetAccessStop { get; }

	public static UseEntityCommandDescription ResetAccessStart { get; }

	public static UseEntityCommandDescription ResetAccessStop { get; }

	public static UseEntityCommandDescription CloseSafeStart { get; }

	public static UseEntityCommandDescription CloseSafeStop { get; }

	public static UseEntityCommandDescription UseSwitch { get; }

	public static UseEntityCommandDescription TakeCashStart { get; }

	public static UseEntityCommandDescription TakeCashStop { get; }

	public static UseEntityCommandDescription PutCargoInInventory { get; }

	public static UseEntityCommandDescription RepairBreach { get; }

	public static UseEntityCommandDescription RepairBreachStop { get; }

	public static UseEntityCommandDescription ChargeCumulativeItem { get; }

	public static UseEntityCommandDescription ChargeCumulativeItemStop { get; }

	public static UseEntityCommandDescription RaidDefenseBlock { get; }

	public static UseEntityCommandDescription RaidDefenseBlockStop { get; }

	public static UseEntityCommandDescription RepairDefenseBlock { get; }

	public static UseEntityCommandDescription RepairDefenseBlockStop { get; }

	public static UseEntityCommandDescription FirstAidCabinetUse { get; }

	public static UseEntityCommandDescription FirstAidCabinetUseStop { get; }

	public static UseEntityCommandDescription CargoProductionWorkbenchSetRecipeFromCargo { get; }

	public static UseEntityCommandDescription CargoProductionWorkbenchUnsetRecipe { get; }

	public static UseEntityCommandDescription CollectChargedCargoRewardStart { get; }

	public static UseEntityCommandDescription CollectChargedCargoRewardStop { get; }

	public static UseEntityCommandDescription EvictStart { get; }

	public static UseEntityCommandDescription EvictStop { get; }

	public static UseEntityCommandDescription RemovePoopPileStart { get; }

	public static UseEntityCommandDescription RemovePoopPileStop { get; }

	public static UseEntityCommandDescription UsePointOfInterestStart { get; }

	public static UseEntityCommandDescription UsePointOfInterestStop { get; }

	public static UseEntityCommandDescription RepairLaunderingCableStart { get; }

	public static UseEntityCommandDescription RepairLaunderingCableStop { get; }

	public static UseEntityCommandDescription HackSecurityPanelStart { get; }

	public static UseEntityCommandDescription HackSecurityPanelStop { get; }

	public static UseEntityCommandDescription RepairSecurityPanelStart { get; }

	public static UseEntityCommandDescription RepairSecurityPanelStop { get; }

	public static UseEntityCommandDescription UseHideObjectStart { get; }

	public static UseEntityCommandDescription CheckHideObjectStart { get; }

	public static UseEntityCommandDescription UseHideObjectStop { get; }

	public static UseEntityCommandDescription ForceArrestTargetStart { get; }

	public static UseEntityCommandDescription ForceArrestTargetStop { get; }

	private UseEntityCommandDescription(string id, bool checkInteract = false)
		: base(null, 0)
	{
	}
}
