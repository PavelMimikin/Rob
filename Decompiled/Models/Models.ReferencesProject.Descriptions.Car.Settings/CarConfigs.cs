using System.Collections.Generic;
using Models.References.Car.Settings;

namespace Models.ReferencesProject.Descriptions.Car.Settings;

public static class CarConfigs
{
	public static CarConfig Default { get; }

	private static CarConfig New(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, long disableSirenDelay, float environmentCollisionVerticalFrictionVerticalDotLimit, float environmentCollisionEdgesFrictionVerticalDotSoftLimit, float environmentCollisionEdgesFrictionVerticalDotHardLimit, float environmentCollisionEdgesFrictionHorizontalDotSoftLimit, float environmentCollisionEdgesFrictionHorizontalDotHardLimit, float environmentCollisionFlipFrictionVerticalDotLimit, IReadOnlyDictionary<byte, float> wheelsFrictionStiffnessModifiersBySurfaceType, float deathFromWaterOffsetY)
	{
		return null;
	}
}
