using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Helicopter;

namespace Models.ReferencesProject.Descriptions.Helicopter
{
	public static class HelicopterHandlingDescriptions
	{
		private static readonly Enum<HelicopterHandlingDescription> _enum;

		[CompilerGenerated]
		private static readonly HelicopterHandlingDescription _003CRomanovR22_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HelicopterHandlingDescription _003CRomanovR8_1_003Ek__BackingField;

		public static ReadOnlyEnum<HelicopterHandlingDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static HelicopterHandlingDescription RomanovR22_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR22_1_003Ek__BackingField;
			}
		}

		public static HelicopterHandlingDescription RomanovR8_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR8_1_003Ek__BackingField;
			}
		}

		private static HelicopterHandlingDescription New(string id, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float linearVelocityDamping, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float maxTiltAngleDegree, float sideSlipForceModifier, float sideSlipTorqueModifier, float maxHeightSoft, float maxHeightHard, float tiltAdditionalForceModifier)
		{
			return null;
		}
	}
}
