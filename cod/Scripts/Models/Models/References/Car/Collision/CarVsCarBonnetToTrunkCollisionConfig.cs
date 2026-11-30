using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Collision
{
	[BinarySerializable]
	public class CarVsCarBonnetToTrunkCollisionConfig
	{
		[CompilerGenerated]
		private readonly float _003CDirectionLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTurnWheelsMinSpeedSum_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTurnWheelsMinContactSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTurnWheelsDuration_003Ek__BackingField;

		public float DirectionLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CDirectionLimit_003Ek__BackingField;
			}
		}

		public float TurnWheelsMinSpeedSum
		{
			[CompilerGenerated]
			get
			{
				return _003CTurnWheelsMinSpeedSum_003Ek__BackingField;
			}
		}

		public float TurnWheelsMinContactSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CTurnWheelsMinContactSpeed_003Ek__BackingField;
			}
		}

		public long TurnWheelsDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CTurnWheelsDuration_003Ek__BackingField;
			}
		}

		public CarVsCarBonnetToTrunkCollisionConfig(float directionLimit, float turnWheelsMinSpeedSum, float turnWheelsMinContactSpeed, long turnWheelsDuration)
		{
		}
	}
}
