using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Transmission
{
	[BinarySerializable]
	public class CarTransmissionGearDescription
	{
		[CompilerGenerated]
		private readonly float _003CShiftDownVelocityNormalized_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CShiftUpVelocityNormalized_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAccelerationNormalized_003Ek__BackingField;

		public float ShiftDownVelocityNormalized
		{
			[CompilerGenerated]
			get
			{
				return _003CShiftDownVelocityNormalized_003Ek__BackingField;
			}
		}

		public float ShiftUpVelocityNormalized
		{
			[CompilerGenerated]
			get
			{
				return _003CShiftUpVelocityNormalized_003Ek__BackingField;
			}
		}

		public float AccelerationNormalized
		{
			[CompilerGenerated]
			get
			{
				return _003CAccelerationNormalized_003Ek__BackingField;
			}
		}

		public CarTransmissionGearDescription(float accelerationNormalized, float shiftDownVelocityNormalized, float shiftUpVelocityNormalized)
		{
		}
	}
}
