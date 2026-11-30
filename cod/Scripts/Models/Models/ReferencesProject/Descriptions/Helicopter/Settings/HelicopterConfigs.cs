using System.Runtime.CompilerServices;
using Models.References.Helicopter.Settings;

namespace Models.ReferencesProject.Descriptions.Helicopter.Settings
{
	public static class HelicopterConfigs
	{
		[CompilerGenerated]
		private static readonly HelicopterConfig _003CDefault_003Ek__BackingField;

		public static HelicopterConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static HelicopterConfig New(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, int minTouchGroundWheelsForGroundedHandlingState, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, float deathFromWaterOffsetY)
		{
			return null;
		}
	}
}
