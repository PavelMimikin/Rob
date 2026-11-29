using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public record LocationEnterPoint(OrientedPoint Ground, OrientedPoint Helicopter)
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

	public OrientedPoint Ground { get; set; }

	public OrientedPoint Helicopter { get; set; }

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
	public virtual bool Equals(LocationEnterPoint? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationEnterPoint(LocationEnterPoint original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out OrientedPoint Ground, out OrientedPoint Helicopter)
	{
		Ground = null;
		Helicopter = null;
	}
}
