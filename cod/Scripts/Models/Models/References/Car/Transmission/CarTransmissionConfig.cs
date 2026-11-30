using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Transmission
{
	[BinarySerializable]
	public class CarTransmissionConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxForwardGearsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxGearsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CReverseGear_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CFirstGear_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CReverseGearStartVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAirResistanceMinAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAirResistanceMaxAcceleration_003Ek__BackingField;

		public int MaxForwardGearsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxForwardGearsCount_003Ek__BackingField;
			}
		}

		public int MaxGearsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxGearsCount_003Ek__BackingField;
			}
		}

		public int ReverseGear
		{
			[CompilerGenerated]
			get
			{
				return _003CReverseGear_003Ek__BackingField;
			}
		}

		public int FirstGear
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstGear_003Ek__BackingField;
			}
		}

		public float ReverseGearStartVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CReverseGearStartVelocity_003Ek__BackingField;
			}
		}

		public float AirResistanceMinAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CAirResistanceMinAcceleration_003Ek__BackingField;
			}
		}

		public float AirResistanceMaxAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CAirResistanceMaxAcceleration_003Ek__BackingField;
			}
		}

		public CarTransmissionConfig(int maxForwardGearsCount, int reverseGear, int firstGear, float reverseGearStartVelocity, float airResistanceMinAcceleration, float airResistanceMaxAcceleration)
		{
		}
	}
}
