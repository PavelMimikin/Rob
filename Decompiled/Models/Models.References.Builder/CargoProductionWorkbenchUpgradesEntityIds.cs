using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoProductionWorkbench;

namespace Models.References.Builder;

public record CargoProductionWorkbenchUpgradesEntityIds(IReadOnlyDictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, int> ResultWeightsEntityIds)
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

	public IReadOnlyDictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, int> ResultWeightsEntityIds { get; set; }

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
	public virtual bool Equals(CargoProductionWorkbenchUpgradesEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoProductionWorkbenchUpgradesEntityIds(CargoProductionWorkbenchUpgradesEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, int> ResultWeightsEntityIds)
	{
		ResultWeightsEntityIds = null;
	}
}
