using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSetCarSteeringSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<byte[]> _maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve;

		private readonly IPrimitiveData<float> _maxSteeringAngle;

		private readonly IPrimitiveData<byte[]> _steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve;

		private readonly IPrimitiveData<float> _steeringAngleChangeSpeed;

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

		public byte[] MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
		{
			get
			{
				return null;
			}
		}

		public float MaxSteeringAngle
		{
			get
			{
				return 0f;
			}
		}

		public byte[] SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
		{
			get
			{
				return null;
			}
		}

		public float SteeringAngleChangeSpeed
		{
			get
			{
				return 0f;
			}
		}

		public CheatSetCarSteeringSettingsOverrideMessage(CarDescription car, byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float maxSteeringAngle, byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed)
		{
		}

		public CheatSetCarSteeringSettingsOverrideMessage()
		{
		}
	}
}
