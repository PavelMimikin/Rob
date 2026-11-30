using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class OrientedPoint : IEquatable<OrientedPoint>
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

		public OrientedPoint(Vector3 Position, Quaternion Orientation)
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
		public static bool operator !=(OrientedPoint left, OrientedPoint right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(OrientedPoint left, OrientedPoint right)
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
		public virtual bool Equals(OrientedPoint other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OrientedPoint(OrientedPoint original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 Position, out Quaternion Orientation)
		{
			Position = default(Vector3);
			Orientation = default(Quaternion);
		}
	}
}
