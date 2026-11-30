using Models.Data.SettingsOverride.Helicopters;

namespace Models.Models.HelicopterHandlingSettingsOverride
{
	public class HelicopterHandlingSettingsOverrideModel
	{
		private readonly HelicopterHandlingSettingsOverrideData _data;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

		public float MainRotorCruiseAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float MainRotorThrustMaxAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float MainRotorThrustMaxDeceleration
		{
			get
			{
				return 0f;
			}
		}

		public float MaxPositiveVerticalVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float MaxNegativeVerticalVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float MaxHeightSoft
		{
			get
			{
				return 0f;
			}
		}

		public float MaxHeightHard
		{
			get
			{
				return 0f;
			}
		}

		public float LinearVelocityDamping
		{
			get
			{
				return 0f;
			}
		}

		public float RotationResistanceAroundX
		{
			get
			{
				return 0f;
			}
		}

		public float RotationResistanceAroundY
		{
			get
			{
				return 0f;
			}
		}

		public float RotationResistanceAroundZ
		{
			get
			{
				return 0f;
			}
		}

		public float TiltAccelerationAroundX
		{
			get
			{
				return 0f;
			}
		}

		public float TiltAccelerationAroundZ
		{
			get
			{
				return 0f;
			}
		}

		public float RotationAccelerationAroundY
		{
			get
			{
				return 0f;
			}
		}

		public float MaxTiltAngleCos
		{
			get
			{
				return 0f;
			}
		}

		public float TiltAdditionalForceModifier
		{
			get
			{
				return 0f;
			}
		}

		public float SideSlipForceModifier
		{
			get
			{
				return 0f;
			}
		}

		public float SideSlipTorqueModifier
		{
			get
			{
				return 0f;
			}
		}

		public HelicopterHandlingSettingsOverrideModel(HelicopterHandlingSettingsOverrideData data)
		{
		}

		public void SetOverrideData(float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float maxHeightSoft, float maxHeightHard, float linearVelocityDamping, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float maxTiltAngleCos, float tiltAdditionalForceModifier, float sideSlipForceModifier, float sideSlipTorqueModifier)
		{
		}
	}
}
