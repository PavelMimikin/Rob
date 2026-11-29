using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Physics;
using References.Attributes;

namespace Models.Physics.Shapes.Compound;

[BinarySerializable]
public record CompoundShapeHullItem(in Vector3 LocalPosition, in Quaternion LocalOrientation, PhysicsHullShapesDescription HullDef, float Restitution, float Friction, int HitType, byte SurfaceType)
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

	public Vector3 LocalPosition { get; set; }

	public Quaternion LocalOrientation { get; set; }

	public PhysicsHullShapesDescription HullDef { get; set; }

	public float Restitution { get; set; }

	public float Friction { get; set; }

	public int HitType { get; set; }

	public byte SurfaceType { get; set; }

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
	public virtual bool Equals(CompoundShapeHullItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CompoundShapeHullItem(CompoundShapeHullItem original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 LocalPosition, out Quaternion LocalOrientation, out PhysicsHullShapesDescription HullDef, out float Restitution, out float Friction, out int HitType, out byte SurfaceType)
	{
		LocalPosition = default;
		LocalOrientation = default;
		HullDef = null;
		Restitution = default;
		Friction = default;
		HitType = default;
		SurfaceType = default;
	}
}
