using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoOpenWorkbench;

namespace Models.References.Builder;

public record CargoOpenWorkbenchUpgradeSlotsEntityIds(IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotsEntityIds, IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotsEntityIds { get; set; }

	public IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(CargoOpenWorkbenchUpgradeSlotsEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoOpenWorkbenchUpgradeSlotsEntityIds(CargoOpenWorkbenchUpgradeSlotsEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotsEntityIds, out IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
	{
		AdditionalSlotsEntityIds = null;
		SpeedupSlotsEntityIds = null;
	}
}
