using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Interact;

namespace Models.References.FirstAidCabinet;

public record LocationFirstAidCabinetDescription(int EntityId, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, InteractDescription InteractDescription)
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

	public int EntityId { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

	public Vector3 InteractPoint { get; set; }

	public InteractDescription InteractDescription { get; set; }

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
	public virtual bool Equals(LocationFirstAidCabinetDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationFirstAidCabinetDescription(LocationFirstAidCabinetDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out InteractDescription InteractDescription)
	{
		EntityId = default;
		Position = default;
		Orientation = default;
		InteractPoint = default;
		InteractDescription = null;
	}
}
