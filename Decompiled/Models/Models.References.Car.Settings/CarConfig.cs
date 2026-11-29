using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Car.Settings;

[BinarySerializable]
public class CarConfig
{
	public float SuspensionLimitAllowedPenetration { get; }

	public float SuspensionLimitErrorCorrection { get; }

	public float SuspensionLimitRestitution { get; }

	public float MaxAngleFromWheelsToGroundSurfaceInDegree { get; }

	public float LargeSlopeGroundSurfaceAngleInDegree { get; }

	public float MaxAngleFromWheelsToGroundSurfaceCos { get; }

	public float LargeSlopeGroundSurfaceAngleCos { get; }

	public bool TakeLargeSlopeAsGround { get; }

	public long DisableSirenDelay { get; }

	public float EnvironmentCollisionVerticalFrictionVerticalDotLimit { get; }

	public float EnvironmentCollisionEdgesFrictionVerticalDotSoftLimit { get; }

	public float EnvironmentCollisionEdgesFrictionVerticalDotHardLimit { get; }

	public float EnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit { get; }

	public float EnvironmentCollisionEdgesFrictionHorizontalDotHardLimit { get; }

	public float EnvironmentCollisionFlipFrictionVerticalDotLimit { get; }

	public IReadOnlyDictionary<byte, float> WheelsFrictionStiffnessModifiersBySurfaceType { get; }

	public float DeathFromWaterOffsetY { get; }

	public CarConfig(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, long disableSirenDelay, float environmentCollisionVerticalFrictionVerticalDotLimit, float environmentCollisionEdgesFrictionVerticalDotSoftLimit, float environmentCollisionEdgesFrictionVerticalDotHardLimit, float environmentCollisionEdgesFrictionHorizontalDotSoftLimit, float environmentCollisionEdgesFrictionHorizontalDotHardLimit, float environmentCollisionFlipFrictionVerticalDotLimit, IReadOnlyDictionary<byte, float> wheelsFrictionStiffnessModifiersBySurfaceType, float deathFromWaterOffsetY)
	{
	}
}
