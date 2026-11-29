using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public record PlotGarageSlotDescription(Vector3 Position, Quaternion Orientation, float InitialDirtyLevel)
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

	public Quaternion Orientation { get; set; }

	public float InitialDirtyLevel { get; set; }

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
	public virtual bool Equals(PlotGarageSlotDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PlotGarageSlotDescription(PlotGarageSlotDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out Quaternion Orientation, out float InitialDirtyLevel)
	{
		Position = default;
		Orientation = default;
		InitialDirtyLevel = default;
	}
}
