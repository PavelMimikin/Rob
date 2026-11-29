using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.FirstAidCabinet;

namespace Game.Shared;

public record SpawnByMainBuildingCommand(FirstAidCabinetSlotDescription FirstAidCabinetSlot) : ReviveCommand(null)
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
	public virtual bool Equals(SpawnByMainBuildingCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SpawnByMainBuildingCommand(SpawnByMainBuildingCommand original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out FirstAidCabinetSlotDescription FirstAidCabinetSlot)
	{
		FirstAidCabinetSlot = null;
	}
}
