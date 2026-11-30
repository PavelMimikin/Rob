using System.Runtime.CompilerServices;
using Models.References.Car.Transmission;

namespace Models.ReferencesProject.Descriptions.Car
{
	public static class CarTransmissionConfigs
	{
		[CompilerGenerated]
		private static readonly CarTransmissionConfig _003CDefault_003Ek__BackingField;

		public static CarTransmissionConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static CarTransmissionConfig New(int maxForwardGearsCount, int reverseGear, int firstGear, float reverseGearStartVelocity, float airResistanceMinAcceleration, float airResistanceMaxAcceleration)
		{
			return null;
		}
	}
}
