using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.References.Plot;

public record ArchitectTableDescription(int ModelEntityId, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, CollidersDescription Colliders, IReadOnlyList<OBB> Obbs, AABB Aabb, InteractDescription InteractDescription)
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

	public int ModelEntityId { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

	public Vector3 InteractPoint { get; set; }

	public CollidersDescription Colliders { get; set; }

	public IReadOnlyList<OBB> Obbs { get; set; }

	public AABB Aabb { get; set; }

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
	public virtual bool Equals(ArchitectTableDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ArchitectTableDescription(ArchitectTableDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out CollidersDescription Colliders, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out InteractDescription InteractDescription)
	{
		ModelEntityId = default;
		Position = default;
		Orientation = default;
		InteractPoint = default;
		Colliders = null;
		Obbs = null;
		Aabb = default;
		InteractDescription = null;
	}
}
