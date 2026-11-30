using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Car
{
	public class CarWheelData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSpringLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTouchGround_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte> _003CGroundSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSlipRatio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSlipRatioSignPositive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSlipAngle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSlipAngleSignPositive_003Ek__BackingField;

		public IPrimitiveData<int> SpringLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSpringLength_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsTouchGround
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTouchGround_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte> GroundSurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundSurfaceType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SlipRatio
		{
			[CompilerGenerated]
			get
			{
				return _003CSlipRatio_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSlipRatioSignPositive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSlipRatioSignPositive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SlipAngle
		{
			[CompilerGenerated]
			get
			{
				return _003CSlipAngle_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSlipAngleSignPositive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSlipAngleSignPositive_003Ek__BackingField;
			}
		}
	}
}
