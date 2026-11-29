using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoInventory;

namespace Models.References.Builder;

public record CargoChargeWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoInventorySlotDescription, int> CargoInventorySlotEntityIds, CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds)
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

	public IReadOnlyDictionary<CargoInventorySlotDescription, int> CargoInventorySlotEntityIds { get; set; }

	public CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds { get; set; }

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
	public virtual bool Equals(CargoChargeWorkbenchEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoChargeWorkbenchEntityIds(CargoChargeWorkbenchEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoInventorySlotDescription, int> CargoInventorySlotEntityIds, out CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds)
	{
		ModelEntityId = default;
		CargoInventorySlotEntityIds = null;
		UpgradesEntityIds = null;
	}
}
