using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Builder;
using Models.References.FirstAidCabinet;

namespace Game.Shared;

public record SpawnByOutBuildingCommand(OutbuildingSlotDescription OutbuildingSlot, FirstAidCabinetSlotDescription FirstAidCabinetSlot) : ReviveCommand(null)
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public OutbuildingSlotDescription OutbuildingSlot { get; set; }

	public FirstAidCabinetSlotDescription FirstAidCabinetSlot { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(SpawnByOutBuildingCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SpawnByOutBuildingCommand(SpawnByOutBuildingCommand original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out FirstAidCabinetSlotDescription FirstAidCabinetSlot)
	{
		OutbuildingSlot = null;
		FirstAidCabinetSlot = null;
	}
}
