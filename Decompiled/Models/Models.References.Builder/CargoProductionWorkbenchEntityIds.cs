using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoProductionWorkbench;

namespace Models.References.Builder;

public record CargoProductionWorkbenchEntityIds(int ModelEntityId, CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds, IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, int> ResultCargoSlotsEntityIds)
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

	public CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds { get; set; }

	public IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, int> ResultCargoSlotsEntityIds { get; set; }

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
	public virtual bool Equals(CargoProductionWorkbenchEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoProductionWorkbenchEntityIds(CargoProductionWorkbenchEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds, out IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, int> ResultCargoSlotsEntityIds)
	{
		ModelEntityId = default;
		UpgradesEntityIds = null;
		ResultCargoSlotsEntityIds = null;
	}
}
