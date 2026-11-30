using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Models.References.Physics;
using References.Attributes;

namespace Models.Physics.Shapes.Compound
{
	[BinarySerializable]
	public class CompoundShapeHullItem : IEquatable<CompoundShapeHullItem>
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

		public Vector3 LocalPosition { get; set; }

		public Quaternion LocalOrientation { get; set; }

		public PhysicsHullShapesDescription HullDef { get; set; }

		public float Restitution { get; set; }

		public float Friction { get; set; }

		public int HitType { get; set; }

		public byte SurfaceType { get; set; }

		public CompoundShapeHullItem([In][IsReadOnly] ref Vector3 LocalPosition, [In][IsReadOnly] ref Quaternion LocalOrientation, PhysicsHullShapesDescription HullDef, float Restitution, float Friction, int HitType, byte SurfaceType)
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
		public static bool operator !=(CompoundShapeHullItem left, CompoundShapeHullItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CompoundShapeHullItem left, CompoundShapeHullItem right)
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
		public virtual bool Equals(CompoundShapeHullItem other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CompoundShapeHullItem([System.Runtime.CompilerServices.Nullable(1)] CompoundShapeHullItem original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 LocalPosition, out Quaternion LocalOrientation, out PhysicsHullShapesDescription HullDef, out float Restitution, out float Friction, out int HitType, out byte SurfaceType)
		{
			LocalPosition = default(Vector3);
			LocalOrientation = default(Quaternion);
			HullDef = null;
			Restitution = default(float);
			Friction = default(float);
			HitType = default(int);
			SurfaceType = default(byte);
		}
	}
}
