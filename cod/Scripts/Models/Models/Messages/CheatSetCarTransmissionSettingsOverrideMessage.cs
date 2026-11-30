using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSetCarTransmissionSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<byte[]> _forwardGears;

		private readonly IPrimitiveData<float> _driveForceAcceleration;

		private readonly IPrimitiveData<float> _reverseDriveForceAcceleration;

		private readonly IPrimitiveData<float> _brakeForceAcceleration;

		private readonly IPrimitiveData<long> _gearShiftDuration;

		private readonly IPrimitiveData<long> _gearShiftCooldown;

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

		public byte[] ForwardGears
		{
			get
			{
				return null;
			}
		}

		public float DriveForceAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float ReverseDriveForceAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float BrakeForceAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public long GearShiftDuration
		{
			get
			{
				return 0L;
			}
		}

		public long GearShiftCooldown
		{
			get
			{
				return 0L;
			}
		}

		public CheatSetCarTransmissionSettingsOverrideMessage(CarDescription car, byte[] forwardGears, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown)
		{
		}

		public CheatSetCarTransmissionSettingsOverrideMessage()
		{
		}
	}
}
