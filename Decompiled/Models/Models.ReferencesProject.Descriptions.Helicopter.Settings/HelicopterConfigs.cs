using Models.References.Helicopter.Settings;

namespace Models.ReferencesProject.Descriptions.Helicopter.Settings;

public static class HelicopterConfigs
{
	public static HelicopterConfig Default { get; }

	private static HelicopterConfig New(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, int minTouchGroundWheelsForGroundedHandlingState, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, float deathFromWaterOffsetY)
	{
		return null;
	}
}
