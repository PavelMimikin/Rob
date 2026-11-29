using System.Numerics;
using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatSetVehicleMessage : Message
{
	private readonly IPrimitiveData<bool> _setPositionAndOrientation;

	private readonly IPrimitiveData<float> _positionX;

	private readonly IPrimitiveData<float> _positionY;

	private readonly IPrimitiveData<float> _positionZ;

	private readonly IPrimitiveData<float> _rotationEulerX;

	private readonly IPrimitiveData<float> _rotationEulerY;

	private readonly IPrimitiveData<float> _rotationEulerZ;

	private readonly IPrimitiveData<bool> _useLocalVelocities;

	private readonly IPrimitiveData<bool> _setLinearVelocity;

	private readonly IPrimitiveData<float> _linearVelocityX;

	private readonly IPrimitiveData<float> _linearVelocityY;

	private readonly IPrimitiveData<float> _linearVelocityZ;

	private readonly IPrimitiveData<bool> _setAngularVelocity;

	private readonly IPrimitiveData<float> _angularVelocityX;

	private readonly IPrimitiveData<float> _angularVelocityY;

	private readonly IPrimitiveData<float> _angularVelocityZ;

	private readonly IPrimitiveData<bool> _setForce;

	private readonly IPrimitiveData<float> _forceLocalArmX;

	private readonly IPrimitiveData<float> _forceLocalArmY;

	private readonly IPrimitiveData<float> _forceLocalArmZ;

	private readonly IPrimitiveData<float> _forceLocalX;

	private readonly IPrimitiveData<float> _forceLocalY;

	private readonly IPrimitiveData<float> _forceLocalZ;

	public override string Type => null;

	public bool SetPositionAndOrientation => false;

	public Vector3 Position => default;

	public Vector3 EulerRotation => default;

	public bool UseLocalVelocities => false;

	public bool SetLinearVelocity => false;

	public Vector3 LinearVelocity => default;

	public bool SetAngularVelocity => false;

	public Vector3 AngularVelocity => default;

	public bool SetForce => false;

	public Vector3 ForceLocalArm => default;

	public Vector3 ForceLocal => default;

	public CheatSetVehicleMessage(bool setPositionAndOrientation, float positionX, float positionY, float positionZ, float rotationEulerX, float rotationEulerY, float rotationEulerZ, bool useLocalVelocities, bool setLinearVelocity, float linearVelocityX, float linearVelocityY, float linearVelocityZ, bool setAngularVelocity, float angularVelocityX, float angularVelocityY, float angularVelocityZ, bool setForce, float forceLocalArmX, float forceLocalArmY, float forceLocalArmZ, float forceLocalX, float forceLocalY, float forceLocalZ)
	{
	}

	public CheatSetVehicleMessage()
	{
	}
}
