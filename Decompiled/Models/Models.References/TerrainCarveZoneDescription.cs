using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public record TerrainCarveZoneDescription(Vector2 Position, Vector2 BasisX, Vector2 BasisZ, Vector2 Size)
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

	public Vector2 Position { get; set; }

	public Vector2 BasisX { get; set; }

	public Vector2 BasisZ { get; set; }

	public Vector2 Size { get; set; }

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
	public virtual bool Equals(TerrainCarveZoneDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TerrainCarveZoneDescription(TerrainCarveZoneDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector2 Position, out Vector2 BasisX, out Vector2 BasisZ, out Vector2 Size)
	{
		Position = default;
		BasisX = default;
		BasisZ = default;
		Size = default;
	}
}
