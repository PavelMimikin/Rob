using Models.Models.HelicopterHandlingSettingsOverride;
using Models.References.Helicopter;

namespace Models.Models.HelicopterHandlingSettings
{
	public class HelicopterHandlingSettingsModel
	{
		private readonly HelicopterHandlingDescription _description;

		private readonly HelicopterHandlingSettingsOverrideModel _overrideModel;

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

		public HelicopterHandlingSettingsModel(HelicopterHandlingDescription description, HelicopterHandlingSettingsOverrideModel overrideModel)
		{
		}
	}
}
