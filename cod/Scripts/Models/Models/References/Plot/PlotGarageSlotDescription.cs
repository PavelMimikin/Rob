using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Plot
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class PlotGarageSlotDescription : IEquatable<PlotGarageSlotDescription>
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

		public PlotGarageSlotDescription(Vector3 Position, Quaternion Orientation, float InitialDirtyLevel)
		{
		}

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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(PlotGarageSlotDescription left, PlotGarageSlotDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PlotGarageSlotDescription left, PlotGarageSlotDescription right)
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
		public virtual bool Equals(PlotGarageSlotDescription other)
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
			Position = default(Vector3);
			Orientation = default(Quaternion);
			InitialDirtyLevel = default(float);
		}
	}
}
