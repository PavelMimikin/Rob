namespace Models.Physics.Types;

public enum PhysicsRigidBodyVsStaticBodyManifoldType
{
	NotFound,
	PlayerVsStaticBox,
	PlayerVsStaticTriangle,
	PlayerVsStaticCapsule,
	PlayerVsStaticHull,
	SphereVsStaticBox,
	SphereVsStaticTriangle,
	SphereVsStaticHull,
	BoxVsStaticBox,
	BoxVsStaticTriangle,
	BoxVsStaticCapsule,
	BoxVsStaticHull,
	RoundedBoxVsStaticBox,
	RoundedBoxVsStaticTriangle,
	RoundedBoxVsStaticCapsule,
	RoundedBoxVsStaticHull,
	HullVsStaticBox,
	HullVsStaticTriangle,
	HullVsStaticCapsule,
	HullVsStaticHull
}
