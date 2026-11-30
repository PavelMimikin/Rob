using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Car
{
	public class CarSteeringData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CAngle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CForceSteeringToLeft_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CForceSteeringEndTs_003Ek__BackingField;

		public IPrimitiveData<float> Angle
		{
			[CompilerGenerated]
			get
			{
				return _003CAngle_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ForceSteeringToLeft
		{
			[CompilerGenerated]
			get
			{
				return _003CForceSteeringToLeft_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ForceSteeringEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CForceSteeringEndTs_003Ek__BackingField;
			}
		}
	}
}
