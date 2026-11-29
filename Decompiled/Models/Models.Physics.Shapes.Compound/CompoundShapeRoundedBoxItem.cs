using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.Physics.Shapes.Compound;

[BinarySerializable]
public record CompoundShapeRoundedBoxItem(in Vector3 LocalPosition, in Quaternion LocalOrientation, float Width, float Height, float Length, float RoundRadius, float Restitution, float Friction, int HitType, byte SurfaceType)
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

	public float Width { get; set; }

	public float Height { get; set; }

	public float Length { get; set; }

	public float RoundRadius { get; set; }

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
	public virtual bool Equals(CompoundShapeRoundedBoxItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CompoundShapeRoundedBoxItem(CompoundShapeRoundedBoxItem original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 LocalPosition, out Quaternion LocalOrientation, out float Width, out float Height, out float Length, out float RoundRadius, out float Restitution, out float Friction, out int HitType, out byte SurfaceType)
	{
		LocalPosition = default;
		LocalOrientation = default;
		Width = default;
		Height = default;
		Length = default;
		RoundRadius = default;
		Restitution = default;
		Friction = default;
		HitType = default;
		SurfaceType = default;
	}
}
