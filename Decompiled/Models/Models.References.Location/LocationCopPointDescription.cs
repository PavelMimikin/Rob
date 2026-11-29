using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public record LocationCopPointDescription(bool IsAvailable, Vector3 ChangeRolePoint, int CarSpawnerEntityId, int HelicopterSpawnerEntityId, IReadOnlyList<OrientedPoint> AfterDeathPoints, int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription, HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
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

	public bool IsAvailable { get; set; }

	public Vector3 ChangeRolePoint { get; set; }

	public int CarSpawnerEntityId { get; set; }

	public int HelicopterSpawnerEntityId { get; set; }

	public IReadOnlyList<OrientedPoint> AfterDeathPoints { get; set; }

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
	public virtual bool Equals(LocationCopPointDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationCopPointDescription(LocationCopPointDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out bool IsAvailable, out Vector3 ChangeRolePoint, out int CarSpawnerEntityId, out int HelicopterSpawnerEntityId, out IReadOnlyList<OrientedPoint> AfterDeathPoints, out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription, out HashSet<PhysicsBodyId> InteractIgnoreStaticBodies)
	{
		IsAvailable = default;
		ChangeRolePoint = default;
		CarSpawnerEntityId = default;
		HelicopterSpawnerEntityId = default;
		AfterDeathPoints = null;
		EntityId = default;
		InteractPoint = default;
		InteractDescription = null;
		InteractIgnoreStaticBodies = null;
	}
}
