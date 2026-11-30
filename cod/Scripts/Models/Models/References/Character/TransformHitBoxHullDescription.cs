using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.References.Physics;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class TransformHitBoxHullDescription
	{
		[CompilerGenerated]
		private readonly int _003CHitType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsHullShapesDescription _003CHullDef_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CLocalOrientation_003Ek__BackingField;

		public int HitType
		{
			[CompilerGenerated]
			get
			{
				return _003CHitType_003Ek__BackingField;
			}
		}

		public byte SurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CSurfaceType_003Ek__BackingField;
			}
		}

		public PhysicsHullShapesDescription HullDef
		{
			[CompilerGenerated]
			get
			{
				return _003CHullDef_003Ek__BackingField;
			}
		}

		public Vector3 LocalPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPosition_003Ek__BackingField;
			}
		}

		public Quaternion LocalOrientation
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalOrientation_003Ek__BackingField;
			}
		}

		public TransformHitBoxHullDescription(int hitType, byte surfaceType, PhysicsHullShapesDescription hullDef, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Quaternion localOrientation)
		{
		}
	}
}
