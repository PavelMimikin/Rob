using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoChargeWorkbench;

namespace Models.References.Builder;

public record CargoChargeWorkbenchUpgradesEntityIds(IReadOnlyDictionary<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupEntityIds)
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

	public IReadOnlyDictionary<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupEntityIds { get; set; }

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
	public virtual bool Equals(CargoChargeWorkbenchUpgradesEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CargoChargeWorkbenchUpgradesEntityIds(CargoChargeWorkbenchUpgradesEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupEntityIds)
	{
		SpeedupEntityIds = null;
	}
}
