using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using References.Attributes;

namespace Models.Physics.Shapes.Compound
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class CompoundShapeRoundedBoxItem : IEquatable<CompoundShapeRoundedBoxItem>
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

		public CompoundShapeRoundedBoxItem([In][IsReadOnly] ref Vector3 LocalPosition, [In][IsReadOnly] ref Quaternion LocalOrientation, float Width, float Height, float Length, float RoundRadius, float Restitution, float Friction, int HitType, byte SurfaceType)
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
		public static bool operator !=(CompoundShapeRoundedBoxItem left, CompoundShapeRoundedBoxItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CompoundShapeRoundedBoxItem left, CompoundShapeRoundedBoxItem right)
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
		public virtual bool Equals(CompoundShapeRoundedBoxItem other)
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
			LocalPosition = default(Vector3);
			LocalOrientation = default(Quaternion);
			Width = default(float);
			Height = default(float);
			Length = default(float);
			RoundRadius = default(float);
			Restitution = default(float);
			Friction = default(float);
			HitType = default(int);
			SurfaceType = default(byte);
		}
	}
}
