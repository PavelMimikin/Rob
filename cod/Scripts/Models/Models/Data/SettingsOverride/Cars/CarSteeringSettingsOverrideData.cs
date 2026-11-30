using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars
{
	public class CarSteeringSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDataVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CMaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMaxSteeringAngle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte[]> _003CSteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSteeringAngleChangeSpeed_003Ek__BackingField;

		public IPrimitiveData<int> DataVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CDataVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MaxSteeringAngle
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSteeringAngle_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte[]> SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SteeringAngleChangeSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringAngleChangeSpeed_003Ek__BackingField;
			}
		}
	}
}
