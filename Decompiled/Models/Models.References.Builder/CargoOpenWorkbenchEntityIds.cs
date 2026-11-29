using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoOpenWorkbench;

namespace Models.References.Builder;

public record CargoOpenWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, (int SlotEntityId, int SlotInventoryEntityId)> SlotsEntityId, CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds)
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

	public IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, (int SlotEntityId, int SlotInventoryEntityId)> SlotsEntityId { get; set; }

	public CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds { get; set; }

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
	public virtual bool Equals(CargoOpenWorkbenchEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoOpenWorkbenchEntityIds(CargoOpenWorkbenchEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, (int SlotEntityId, int SlotInventoryEntityId)> SlotsEntityId, out CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds)
	{
		ModelEntityId = default;
		SlotsEntityId = null;
		UpgradeSlotsEntityIds = null;
	}
}
