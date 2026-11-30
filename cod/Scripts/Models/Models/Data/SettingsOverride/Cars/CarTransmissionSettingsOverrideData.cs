using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars
{
	public class CarTransmissionSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDataVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CForwardGears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CDriveForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CReverseDriveForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBrakeForceAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGearShiftDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGearShiftCooldown_003Ek__BackingField;

		public IPrimitiveData<int> DataVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CDataVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> ForwardGears
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardGears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> DriveForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CDriveForceAcceleration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> ReverseDriveForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CReverseDriveForceAcceleration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BrakeForceAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CBrakeForceAcceleration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GearShiftDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CGearShiftDuration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GearShiftCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CGearShiftCooldown_003Ek__BackingField;
			}
		}
	}
}
