using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages
{
	public class CheatSetHelicopterHandlingSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<HelicopterDescription> _helicopter;

		private readonly IPrimitiveData<float> _mainRotorCruiseAcceleration;

		private readonly IPrimitiveData<float> _mainRotorThrustMaxAcceleration;

		private readonly IPrimitiveData<float> _mainRotorThrustMaxDeceleration;

		private readonly IPrimitiveData<float> _maxPositiveVerticalVelocity;

		private readonly IPrimitiveData<float> _maxNegativeVerticalVelocity;

		private readonly IPrimitiveData<float> _maxHeightSoft;

		private readonly IPrimitiveData<float> _maxHeightHard;

		private readonly IPrimitiveData<float> _linearVelocityDamping;

		private readonly IPrimitiveData<float> _rotationResistanceAroundX;

		private readonly IPrimitiveData<float> _rotationResistanceAroundY;

		private readonly IPrimitiveData<float> _rotationResistanceAroundZ;

		private readonly IPrimitiveData<float> _tiltAccelerationAroundX;

		private readonly IPrimitiveData<float> _tiltAccelerationAroundZ;

		private readonly IPrimitiveData<float> _rotationAccelerationAroundY;

		private readonly IPrimitiveData<float> _maxTiltAngleCos;

		private readonly IPrimitiveData<float> _tiltAdditionalForceModifier;

		private readonly IPrimitiveData<float> _sideSlipForceModifier;

		private readonly IPrimitiveData<float> _sideSlipTorqueModifier;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public HelicopterDescription Helicopter
		{
			get
			{
				return null;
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

		public CheatSetHelicopterHandlingSettingsOverrideMessage(HelicopterDescription helicopter, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float maxHeightSoft, float maxHeightHard, float linearVelocityDamping, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float maxTiltAngleCos, float tiltAdditionalForceModifier, float sideSlipForceModifier, float sideSlipTorqueModifier)
		{
		}

		public CheatSetHelicopterHandlingSettingsOverrideMessage()
		{
		}
	}
}
