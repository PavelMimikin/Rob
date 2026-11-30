using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class CarUpgradeEffectDescription
	{
		[CompilerGenerated]
		private readonly float _003CForwardMaxVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDriveForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFwLongFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFwLatFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBwLongFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBwLatFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFwBlockFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBwBlockFrictionStiffness_003Ek__BackingField;

		public float ForwardMaxVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardMaxVelocity_003Ek__BackingField;
			}
		}

		public float DriveForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CDriveForceAcceleration_003Ek__BackingField;
			}
		}

		public float FwLongFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFwLongFrictionStiffness_003Ek__BackingField;
			}
		}

		public float FwLatFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFwLatFrictionStiffness_003Ek__BackingField;
			}
		}

		public float BwLongFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBwLongFrictionStiffness_003Ek__BackingField;
			}
		}

		public float BwLatFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBwLatFrictionStiffness_003Ek__BackingField;
			}
		}

		public float FwBlockFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFwBlockFrictionStiffness_003Ek__BackingField;
			}
		}

		public float BwBlockFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBwBlockFrictionStiffness_003Ek__BackingField;
			}
		}

		public CarUpgradeEffectDescription(float forwardMaxVelocity, float driveForceAcceleration, float fwLongFrictionStiffness, float fwLatFrictionStiffness, float bwLongFrictionStiffness, float bwLatFrictionStiffness, float fwBlockFrictionStiffness, float bwBlockFrictionStiffness)
		{
		}
	}
}
