using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Door;

public record LocationDoorBaseDescription(int EntityId, DoorDescription DoorDescription, Vector3 InteractPoint, Vector3 WorldPosition, Quaternion WorldOrientation, DoorOpenDirection OpenDirection)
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

	public DoorDescription DoorDescription { get; set; }

	public Vector3 InteractPoint { get; set; }

	public Vector3 WorldPosition { get; set; }

	public Quaternion WorldOrientation { get; set; }

	public DoorOpenDirection OpenDirection { get; set; }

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
	public virtual bool Equals(LocationDoorBaseDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationDoorBaseDescription(LocationDoorBaseDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out DoorDescription DoorDescription, out Vector3 InteractPoint, out Vector3 WorldPosition, out Quaternion WorldOrientation, out DoorOpenDirection OpenDirection)
	{
		EntityId = default;
		DoorDescription = null;
		InteractPoint = default;
		WorldPosition = default;
		WorldOrientation = default;
		OpenDirection = default;
	}
}
