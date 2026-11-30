using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterHandlingDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CMainRotorCruiseAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMainRotorThrustMaxAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMainRotorThrustMaxDeceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxPositiveVerticalVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxNegativeVerticalVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxHeightSoft_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxHeightHard_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLinearVelocityDamping_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRotationResistanceAroundX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRotationResistanceAroundY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRotationResistanceAroundZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTiltAccelerationAroundX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTiltAccelerationAroundZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRotationAccelerationAroundY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxTiltAngleDegree_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxTiltAngleCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTiltAdditionalForceModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSideSlipForceModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSideSlipTorqueModifier_003Ek__BackingField;

		public float MainRotorCruiseAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CMainRotorCruiseAcceleration_003Ek__BackingField;
			}
		}

		public float MainRotorThrustMaxAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CMainRotorThrustMaxAcceleration_003Ek__BackingField;
			}
		}

		public float MainRotorThrustMaxDeceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CMainRotorThrustMaxDeceleration_003Ek__BackingField;
			}
		}

		public float MaxPositiveVerticalVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPositiveVerticalVelocity_003Ek__BackingField;
			}
		}

		public float MaxNegativeVerticalVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxNegativeVerticalVelocity_003Ek__BackingField;
			}
		}

		public float MaxHeightSoft
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxHeightSoft_003Ek__BackingField;
			}
		}

		public float MaxHeightHard
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxHeightHard_003Ek__BackingField;
			}
		}

		public float LinearVelocityDamping
		{
			[CompilerGenerated]
			get
			{
				return _003CLinearVelocityDamping_003Ek__BackingField;
			}
		}

		public float RotationResistanceAroundX
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationResistanceAroundX_003Ek__BackingField;
			}
		}

		public float RotationResistanceAroundY
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationResistanceAroundY_003Ek__BackingField;
			}
		}

		public float RotationResistanceAroundZ
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationResistanceAroundZ_003Ek__BackingField;
			}
		}

		public float TiltAccelerationAroundX
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltAccelerationAroundX_003Ek__BackingField;
			}
		}

		public float TiltAccelerationAroundZ
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltAccelerationAroundZ_003Ek__BackingField;
			}
		}

		public float RotationAccelerationAroundY
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationAccelerationAroundY_003Ek__BackingField;
			}
		}

		public float MaxTiltAngleDegree
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxTiltAngleDegree_003Ek__BackingField;
			}
		}

		public float MaxTiltAngleCos
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxTiltAngleCos_003Ek__BackingField;
			}
		}

		public float TiltAdditionalForceModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltAdditionalForceModifier_003Ek__BackingField;
			}
		}

		public float SideSlipForceModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CSideSlipForceModifier_003Ek__BackingField;
			}
		}

		public float SideSlipTorqueModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CSideSlipTorqueModifier_003Ek__BackingField;
			}
		}

		public HelicopterHandlingDescription(string id, int index, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float linearVelocityDamping, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float maxTiltAngleDegree, float sideSlipForceModifier, float sideSlipTorqueModifier, float maxHeightSoft, float maxHeightHard, float tiltAdditionalForceModifier)
			: base(null, 0)
		{
		}
	}
}
