using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class MutuallyExclusiveProcessesDescription : EnumItem
{
	private static readonly Enum<MutuallyExclusiveProcessesDescription> _enum;

	public static ReadOnlyEnum<MutuallyExclusiveProcessesDescription> Enum => null;

	public static MutuallyExclusiveProcessesDescription BecomeRobber { get; }

	public static MutuallyExclusiveProcessesDescription TakeCargo { get; }

	public static MutuallyExclusiveProcessesDescription SetDrill { get; }

	public static MutuallyExclusiveProcessesDescription RemoveDrill { get; }

	public static MutuallyExclusiveProcessesDescription CloseSafe { get; }

	public static MutuallyExclusiveProcessesDescription ArrestLoot { get; }

	public static MutuallyExclusiveProcessesDescription TakeCash { get; }

	public static MutuallyExclusiveProcessesDescription Unlock { get; }

	public static MutuallyExclusiveProcessesDescription UnlockWithLockpick { get; }

	public static MutuallyExclusiveProcessesDescription TakeLootObject { get; }

	public static MutuallyExclusiveProcessesDescription ArrestTarget { get; }

	public static MutuallyExclusiveProcessesDescription UncuffTarget { get; }

	public static MutuallyExclusiveProcessesDescription TakeLootNode { get; }

	public static MutuallyExclusiveProcessesDescription ReviveCharacter { get; }

	public static MutuallyExclusiveProcessesDescription RefillEquip { get; }

	public static MutuallyExclusiveProcessesDescription HackSecurityPanel { get; }

	public static MutuallyExclusiveProcessesDescription RepairSecurityPanel { get; }

	public static MutuallyExclusiveProcessesDescription UseHideObject { get; }

	public static MutuallyExclusiveProcessesDescription CheckHideObject { get; }

	public static MutuallyExclusiveProcessesDescription RepairBreachObject { get; }

	public static MutuallyExclusiveProcessesDescription ChargeCumulativeItem { get; }

	public static MutuallyExclusiveProcessesDescription RaidDefenseBlock { get; }

	public static MutuallyExclusiveProcessesDescription RepairDefenseBlock { get; }

	public static MutuallyExclusiveProcessesDescription FirstAidCabinetUse { get; }

	public static MutuallyExclusiveProcessesDescription CollectChargedItemReward { get; }

	public static MutuallyExclusiveProcessesDescription Evict { get; }

	public static MutuallyExclusiveProcessesDescription RemovePoopPile { get; }

	public static MutuallyExclusiveProcessesDescription GetAccess { get; }

	public static MutuallyExclusiveProcessesDescription ResetAccess { get; }

	public static MutuallyExclusiveProcessesDescription RepairLaunderingCable { get; }

	public static MutuallyExclusiveProcessesDescription UsePointOfInterest { get; }

	public static MutuallyExclusiveProcessesDescription ForceArrestTarget { get; }

	private MutuallyExclusiveProcessesDescription(string id)
		: base(null, 0)
	{
	}
}
