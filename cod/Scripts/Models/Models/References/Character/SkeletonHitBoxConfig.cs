using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class SkeletonHitBoxConfig
	{
		[CompilerGenerated]
		private readonly SkeletonHitBoxSphereDescription[] _003CSpheres_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkeletonHitBoxCapsuleDescription[] _003CCapsules_003Ek__BackingField;

		public SkeletonHitBoxSphereDescription[] Spheres
		{
			[CompilerGenerated]
			get
			{
				return _003CSpheres_003Ek__BackingField;
			}
		}

		public SkeletonHitBoxCapsuleDescription[] Capsules
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsules_003Ek__BackingField;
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

		public SkeletonHitBoxConfig(SkeletonHitBoxSphereDescription[] spheres, SkeletonHitBoxCapsuleDescription[] capsules)
		{
		}

		public SkeletonHitBoxSphereDescription GetSphere(int index)
		{
			return null;
		}

		public SkeletonHitBoxCapsuleDescription GetCapsule(int index)
		{
			return null;
		}
	}
}
