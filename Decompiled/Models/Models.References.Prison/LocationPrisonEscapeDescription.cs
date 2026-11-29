using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Prison;

[BinarySerializable]
public record LocationPrisonEscapeDescription(int Index, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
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

	public int Index { get; set; }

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
	public virtual bool Equals(LocationPrisonEscapeDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationPrisonEscapeDescription(LocationPrisonEscapeDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int Index, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
	{
		Index = default;
		EntityId = default;
		InteractPoint = default;
		InteractDescription = null;
		InteractIgnoreStaticBodies = null;
	}
}
