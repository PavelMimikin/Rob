using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Builder;

public record GarageEntityIds<TPlotVehicleSlotDescription>(int GarageId, IReadOnlyDictionary<TPlotVehicleSlotDescription, int> SlotIds)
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

	public int GarageId { get; set; }

	public IReadOnlyDictionary<TPlotVehicleSlotDescription, int> SlotIds { get; set; }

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
	public virtual bool Equals(GarageEntityIds<TPlotVehicleSlotDescription>? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected GarageEntityIds(GarageEntityIds<TPlotVehicleSlotDescription> original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int GarageId, out IReadOnlyDictionary<TPlotVehicleSlotDescription, int> SlotIds)
	{
		GarageId = default;
		SlotIds = null;
	}
}
