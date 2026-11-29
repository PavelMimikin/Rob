using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Tattoo;

[BinarySerializable]
public record LocationTattooUnlockDescription(Vector3 Position, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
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

	public Vector3 Position { get; set; }

	public int EntityId { get; set; }

	public Vector3 InteractPoint { get; set; }

	public InteractDescription InteractDescription { get; set; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; set; }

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
	public virtual bool Equals(LocationTattooUnlockDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationTattooUnlockDescription(LocationTattooUnlockDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
	{
		Position = default;
		EntityId = default;
		InteractPoint = default;
		InteractDescription = null;
		InteractIgnoreStaticBodies = null;
	}
}
