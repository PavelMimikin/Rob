using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location.LocationPlotSpotsPresets
{
	[BinarySerializable]
	public class PlotSpotOrientedPoint : IEquatable<PlotSpotOrientedPoint>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OrientedPoint Point { get; set; }

		public int Index { get; set; }

		public PlotSpotOrientedPoint(OrientedPoint Point, int Index)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(PlotSpotOrientedPoint left, PlotSpotOrientedPoint right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PlotSpotOrientedPoint left, PlotSpotOrientedPoint right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(PlotSpotOrientedPoint other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotSpotOrientedPoint([System.Runtime.CompilerServices.Nullable(1)] PlotSpotOrientedPoint original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OrientedPoint Point, out int Index)
		{
			Point = null;
			Index = default(int);
		}
	}
}
