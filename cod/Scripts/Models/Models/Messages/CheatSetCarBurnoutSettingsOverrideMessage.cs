using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSetCarBurnoutSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<float> _burnoutStartMaxLinearVelocity;

		private readonly IPrimitiveData<float> _burnoutStartMaxAngularVelocity;

		private readonly IPrimitiveData<float> _burnoutMaxLinearVelocity;

		private readonly IPrimitiveData<float> _burnoutMaxAngularVelocity;

		private readonly IPrimitiveData<float> _torqueAcceleration;

		private readonly IPrimitiveData<float> _rotationAxisPairFrictionStiffness;

		private readonly IPrimitiveData<float> _outerFrictionStiffness;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public float BurnoutStartMaxLinearVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutStartMaxAngularVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutMaxLinearVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float BurnoutMaxAngularVelocity
		{
			get
			{
				return 0f;
			}
		}

		public float TorqueAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float RotationAxisPairFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public float OuterFrictionStiffness
		{
			get
			{
				return 0f;
			}
		}

		public CheatSetCarBurnoutSettingsOverrideMessage(CarDescription car, float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness)
		{
		}

		public CheatSetCarBurnoutSettingsOverrideMessage()
		{
		}
	}
}
