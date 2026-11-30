using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class TransformHitBoxDescription
	{
		[CompilerGenerated]
		private readonly TransformHitBoxSphereDescription[] _003CSpheres_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TransformHitBoxCapsuleDescription[] _003CCapsules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TransformHitBoxBoxDescription[] _003CBoxes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TransformHitBoxHullDescription[] _003CHulls_003Ek__BackingField;

		public TransformHitBoxSphereDescription[] Spheres
		{
			[CompilerGenerated]
			get
			{
				return _003CSpheres_003Ek__BackingField;
			}
		}

		public TransformHitBoxCapsuleDescription[] Capsules
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsules_003Ek__BackingField;
			}
		}

		public TransformHitBoxBoxDescription[] Boxes
		{
			[CompilerGenerated]
			get
			{
				return _003CBoxes_003Ek__BackingField;
			}
		}

		public TransformHitBoxHullDescription[] Hulls
		{
			[CompilerGenerated]
			get
			{
				return _003CHulls_003Ek__BackingField;
			}
		}

		public int SpheresCount
		{
			get
			{
				return 0;
			}
		}

		public int CapsulesCount
		{
			get
			{
				return 0;
			}
		}

		public int BoxesCount
		{
			get
			{
				return 0;
			}
		}

		public int HullsCount
		{
			get
			{
				return 0;
			}
		}

		public TransformHitBoxDescription(TransformHitBoxSphereDescription[] spheres, TransformHitBoxCapsuleDescription[] capsules, TransformHitBoxBoxDescription[] boxes, TransformHitBoxHullDescription[] hulls)
		{
		}

		public TransformHitBoxSphereDescription GetSphere(int index)
		{
			return null;
		}

		public TransformHitBoxCapsuleDescription GetCapsule(int index)
		{
			return null;
		}

		public TransformHitBoxBoxDescription GetBox(int index)
		{
			return null;
		}

		public TransformHitBoxHullDescription GetHull(int index)
		{
			return null;
		}
	}
}
