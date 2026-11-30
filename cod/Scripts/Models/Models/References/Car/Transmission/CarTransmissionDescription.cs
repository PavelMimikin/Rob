using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car.Transmission
{
	[BinarySerializable]
	public class CarTransmissionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<CarTransmissionGearDescription> _003CForwardGears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDriveForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CReverseDriveForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBrakeForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CGearShiftDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CGearShiftCooldown_003Ek__BackingField;

		public IReadOnlyList<CarTransmissionGearDescription> ForwardGears
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardGears_003Ek__BackingField;
			}
		}

		public float DriveForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CDriveForceAcceleration_003Ek__BackingField;
			}
		}

		public float ReverseDriveForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CReverseDriveForceAcceleration_003Ek__BackingField;
			}
		}

		public float BrakeForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CBrakeForceAcceleration_003Ek__BackingField;
			}
		}

		public long GearShiftDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CGearShiftDuration_003Ek__BackingField;
			}
		}

		public long GearShiftCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CGearShiftCooldown_003Ek__BackingField;
			}
		}

		public CarTransmissionDescription(string id, int index, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown, IReadOnlyList<CarTransmissionGearDescription> forwardGears)
			: base(null, 0)
		{
		}
	}
}
