using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class CheatSetCarTransmissionSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	private readonly IPrimitiveData<byte[]> _forwardGears;

	private readonly IPrimitiveData<float> _driveForceAcceleration;

	private readonly IPrimitiveData<float> _reverseDriveForceAcceleration;

	private readonly IPrimitiveData<float> _brakeForceAcceleration;

	private readonly IPrimitiveData<long> _gearShiftDuration;

	private readonly IPrimitiveData<long> _gearShiftCooldown;

	public override string Type => null;

	public CarDescription Car => null;

	public byte[] ForwardGears => null;

	public float DriveForceAcceleration => 0f;

	public float ReverseDriveForceAcceleration => 0f;

	public float BrakeForceAcceleration => 0f;

	public long GearShiftDuration => 0L;

	public long GearShiftCooldown => 0L;

	public CheatSetCarTransmissionSettingsOverrideMessage(CarDescription car, byte[] forwardGears, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown)
	{
	}

	public CheatSetCarTransmissionSettingsOverrideMessage()
	{
	}
}
