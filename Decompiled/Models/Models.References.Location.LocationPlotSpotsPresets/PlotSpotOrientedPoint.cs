using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location.LocationPlotSpotsPresets;

[BinarySerializable]
public record PlotSpotOrientedPoint(OrientedPoint Point, int Index)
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

	public OrientedPoint Point { get; set; }

	public int Index { get; set; }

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
	public virtual bool Equals(PlotSpotOrientedPoint? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PlotSpotOrientedPoint(PlotSpotOrientedPoint original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out OrientedPoint Point, out int Index)
	{
		Point = null;
		Index = default;
	}
}
