using References.Attributes;

namespace Models.References.Helicopter.Settings;

[BinarySerializable]
public class HelicopterConfig
{
	public float SuspensionLimitAllowedPenetration { get; }

	public float SuspensionLimitErrorCorrection { get; }

	public float SuspensionLimitRestitution { get; }

	public int MinTouchGroundWheelsForGroundedHandlingState { get; }

	public float MaxAngleFromWheelsToGroundSurfaceInDegree { get; }

	public float LargeSlopeGroundSurfaceAngleInDegree { get; }

	public float MaxAngleFromWheelsToGroundSurfaceCos { get; }

	public float LargeSlopeGroundSurfaceAngleCos { get; }

	public bool TakeLargeSlopeAsGround { get; }

	public float DeathFromWaterOffsetY { get; }

	public HelicopterConfig(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, int minTouchGroundWheelsForGroundedHandlingState, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, float deathFromWaterOffsetY)
	{
	}
}
