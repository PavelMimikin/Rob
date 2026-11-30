using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarStuckSurfaceConfig
	{
		[CompilerGenerated]
		private readonly float _003CLinearVelocityDamping_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAngularVelocityDamping_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CStuckLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSqrStuckLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CStuckSurfaceType_003Ek__BackingField;

		public float LinearVelocityDamping
		{
			[CompilerGenerated]
			get
			{
				return _003CLinearVelocityDamping_003Ek__BackingField;
			}
		}

		public float AngularVelocityDamping
		{
			[CompilerGenerated]
			get
			{
				return _003CAngularVelocityDamping_003Ek__BackingField;
			}
		}

		public float StuckLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CStuckLinearVelocity_003Ek__BackingField;
			}
		}

		public float SqrStuckLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CSqrStuckLinearVelocity_003Ek__BackingField;
			}
		}

		public byte StuckSurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CStuckSurfaceType_003Ek__BackingField;
			}
		}

		public CarStuckSurfaceConfig(float linearVelocityDamping, float angularVelocityDamping, float stuckLinearVelocity, byte stuckSurfaceType)
		{
		}

		public bool IsStuckSurfaceType(byte surfaceType)
		{
			return false;
		}
	}
}
