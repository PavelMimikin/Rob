using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoExchangeWorkbench;

namespace Models.References.Builder;

public record CargoExchangeWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, int> SlotEntityIds, IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupUpgradeSlotEntityIds, IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotUpgradeSlotEntityIds)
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

	public int ModelEntityId { get; set; }

	public IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, int> SlotEntityIds { get; set; }

	public IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupUpgradeSlotEntityIds { get; set; }

	public IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotUpgradeSlotEntityIds { get; set; }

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
	public virtual bool Equals(CargoExchangeWorkbenchEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoExchangeWorkbenchEntityIds(CargoExchangeWorkbenchEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, int> SlotEntityIds, out IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupUpgradeSlotEntityIds, out IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotUpgradeSlotEntityIds)
	{
		ModelEntityId = default;
		SlotEntityIds = null;
		SpeedupUpgradeSlotEntityIds = null;
		AdditionalSlotUpgradeSlotEntityIds = null;
	}
}
