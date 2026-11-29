using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class CheatSetCarSteeringSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	private readonly IPrimitiveData<byte[]> _maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve;

	private readonly IPrimitiveData<float> _maxSteeringAngle;

	private readonly IPrimitiveData<byte[]> _steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve;

	private readonly IPrimitiveData<float> _steeringAngleChangeSpeed;

	public override string Type => null;

	public CarDescription Car => null;

	public byte[] MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve => null;

	public float MaxSteeringAngle => 0f;

	public byte[] SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve => null;

	public float SteeringAngleChangeSpeed => 0f;

	public CheatSetCarSteeringSettingsOverrideMessage(CarDescription car, byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float maxSteeringAngle, byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed)
	{
	}

	public CheatSetCarSteeringSettingsOverrideMessage()
	{
	}
}
